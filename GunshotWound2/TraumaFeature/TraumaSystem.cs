namespace GunshotWound2.TraumaFeature {
    using System.Collections.Generic;
    using Configs;
    using GTA;
    using HealthFeature;
    using PainFeature;
    using PedsFeature;
    using Scellecs.Morpeh;
    using Utils;
    using WoundFeature;

    public sealed class TraumaSystem : ILateSystem {
        private readonly SharedData sharedData;
        private readonly (Traumas.Effects, BaseTraumaEffect)[] effects;

        private Request<TraumaRequest> traumaRequest;
        private Filter pedsWithTraumas;
        private Filter traumaEntities;
        private Stash<Traumas> traumasStash;
        private Stash<TraumaInfo> traumaInfoStash;
        private Stash<ConvertedPed> pedStash;
        private Stash<TotallyHealedEvent> totallyHealedStash;
        private Stash<Health> healthStash;

        public EcsWorld World { get; set; }

        public TraumaSystem(SharedData sharedData) {
            this.sharedData = sharedData;

            effects = new (Traumas.Effects, BaseTraumaEffect)[] {
                (Traumas.Effects.Arms, new ArmsTraumaEffect(this.sharedData)),
                (Traumas.Effects.Legs, new LegsTraumaEffect(this.sharedData)),
                (Traumas.Effects.Heart, new HeartTraumaEffect(this.sharedData)),
                (Traumas.Effects.Lungs, new LungsTraumaEffect(this.sharedData)),
                (Traumas.Effects.Abdomen, new AbdomenTraumaEffect(this.sharedData)),
                (Traumas.Effects.Spine, new SpineTraumaEffect(this.sharedData)),
                (Traumas.Effects.Head, new HeadTraumaEffect(this.sharedData)),
            };
        }

        public void OnAwake() {
            traumaRequest = World.GetRequest<TraumaRequest>();
            pedsWithTraumas = World.Filter.With<ConvertedPed>().With<Traumas>();
            traumaEntities = World.Filter.With<TraumaInfo>();

            traumasStash = World.GetStash<Traumas>();
            traumaInfoStash = World.GetStash<TraumaInfo>();
            pedStash = World.GetStash<ConvertedPed>();
            totallyHealedStash = World.GetStash<TotallyHealedEvent>();
            healthStash = World.GetStash<Health>();
        }

        public void OnUpdate(float deltaTime) {
            ProcessRequests();
            UpdateActiveTraumas();
            RemoveOrphanTraumas();
        }

        private void ProcessRequests() {
            foreach (TraumaRequest request in traumaRequest.Consume()) {
                if (request.target.IsNullOrDisposed()) {
                    sharedData.logger.WriteWarning("Can't find target for trauma");
                    continue;
                }

                ref ConvertedPed convertedPed = ref pedStash.Get(request.target, out bool isConverted);
                if (!isConverted) {
                    sharedData.logger.WriteWarning("Not valid target for trauma");
                    continue;
                }

                ProcessRequest(request, ref convertedPed);
            }
        }

        private void UpdateActiveTraumas() {
            foreach (EcsEntity entity in pedsWithTraumas) {
                ref Traumas traumas = ref traumasStash.Get(entity);
                ref ConvertedPed convertedPed = ref pedStash.Get(entity);
                if (totallyHealedStash.Has(entity)) {
                    CancelAllTraumaEffects(entity, ref traumas, ref convertedPed);
                } else {
                    IterateTraumaEffects(entity, ref traumas, ref convertedPed);
                }
            }
        }

        private void RemoveOrphanTraumas() {
            foreach (EcsEntity entity in traumaEntities) {
                ref TraumaInfo traumaInfo = ref traumaInfoStash.Get(entity);
                if (traumaInfo.target.IsNullOrDisposed()) {
                    World.RemoveEntity(entity);
                }
            }
        }

        private void ProcessRequest(in TraumaRequest request, ref ConvertedPed convertedPed) {
            EcsEntity traumaEntity = World.CreateEntity();
            BodyPartConfig.BodyPart bodyPart = request.targetBodyPart;

            var bluntDamage = true;
            EcsEntity parentEntity = request.parentBleeding;
            bool parentEntityExists = !parentEntity.IsNullOrDisposed();
            if (parentEntityExists) {
                ref Bleeding bleeding = ref parentEntity.GetComponent<Bleeding>(out bool hasBleeding);
                if (hasBleeding) {
                    bluntDamage = bleeding.bluntDamageReason;
                }
            }

            (string key, int weight)[] possibleTraumas = bluntDamage
                    ? bodyPart.BluntTraumas
                    : bodyPart.PenetratingTraumas;

            string traumaKey = sharedData.weightRandom.GetValueWithWeights(possibleTraumas);
#if DEBUG
            sharedData.logger.WriteInfo($"Selected crit {traumaKey} for {bodyPart.Key} at {convertedPed.name}");
#endif
            TraumaConfig.Trauma trauma = sharedData.mainConfig.traumaConfig.Traumas[traumaKey];
            DBPContainer dbp = trauma.DBP * sharedData.mainConfig.woundConfig.GlobalMultipliers * bodyPart.DBPMults;
#if DEBUG
            sharedData.logger.WriteInfo($"Final trauma DBP:{dbp.ToString()}");
#endif

            EcsEntity targetEntity = request.target;
            string traumaName = sharedData.localeConfig.GetTranslation(trauma.LocKey);
            targetEntity.GetComponent<Health>().DealDamage(dbp.damage, traumaName);
            targetEntity.GetComponent<Pain>().AddInjuryPain(dbp.pain);

            string reason = sharedData.localeConfig.TraumaType;
            traumaEntity.SetComponent(new TraumaInfo {
                target = targetEntity,
                bodyPart = bodyPart,
                name = traumaName,
                reason = reason,
                time = Game.GameTime,
            });

            bool hasBleed = dbp.bleed > 0f;
            if (hasBleed) {
                if (trauma.InternalBleeding) {
                    targetEntity.CreateInternalBleeding(bodyPart, dbp.bleed, traumaName, reason, traumaEntity);
                } else {
                    targetEntity.CreateCommonBleeding(bodyPart, dbp.bleed, traumaName, reason, bluntDamageReason: true,
                                                      entity: traumaEntity);
                }
            }

            if (parentEntityExists) {
                ref WoundData woundData = ref parentEntity.GetComponent<WoundData>(out bool hasWoundData);
                if (hasWoundData) {
                    if (hasBleed) {
                        woundData.totalBleed += dbp.bleed;
                    }

                    woundData.totalPain += dbp.pain;
                }
            }

            if (trauma.CanGeneratePain) {
                traumaEntity.SetComponent(new PainGenerator {
                    target = targetEntity,
                    moveRate = trauma.PainRateWhenMoving,
                    runRate = trauma.PainRateWhenRunning,
                    aimRate = trauma.PainRateWhenAiming,
                });
            }

            ref Traumas activeTraumas = ref traumasStash.AddOrGet(targetEntity);
            activeTraumas.traumas ??= new HashSet<EcsEntity>(4);
            activeTraumas.traumas.Add(traumaEntity);

            if (trauma.Effect != Traumas.Effects.Spine) {
                ApplyEffect(targetEntity, bodyPart, ref activeTraumas, ref convertedPed, trauma.Effect, trauma.EffectMessage);
                return;
            }

            bool realSpineTrauma = convertedPed.isPlayer
                    ? sharedData.mainConfig.playerConfig.RealisticSpineDamage
                    : sharedData.mainConfig.pedsConfig.RealisticSpineDamage;

            if (realSpineTrauma) {
                ApplyEffect(targetEntity, bodyPart, ref activeTraumas, ref convertedPed, Traumas.Effects.Spine, trauma.EffectMessage);
            } else {
                ApplyEffect(targetEntity, bodyPart, ref activeTraumas, ref convertedPed, Traumas.Effects.Arms, trauma.EffectMessage);
                ApplyEffect(targetEntity, bodyPart, ref activeTraumas, ref convertedPed, Traumas.Effects.Legs, trauma.EffectMessage);
            }
        }

        public void Dispose() {
            foreach (EcsEntity entity in pedsWithTraumas) {
                ref Traumas traumas = ref traumasStash.Get(entity);
                ref ConvertedPed convertedPed = ref pedStash.Get(entity);
                CancelAllTraumaEffects(entity, ref traumas, ref convertedPed);
            }
        }

        private void ApplyEffect(EcsEntity entity,
                                 in BodyPartConfig.BodyPart bodyPart,
                                 ref Traumas traumas,
                                 ref ConvertedPed convertedPed,
                                 Traumas.Effects newEffect,
                                 bool showEffectMessage) {
            foreach ((Traumas.Effects type, BaseTraumaEffect effect) in effects) {
                if (newEffect != type) {
                    continue;
                }

                if (traumas.HasActive(type)) {
                    effect.Repeat(entity, ref convertedPed);
                    break;
                }

#if DEBUG
                sharedData.logger.WriteInfo($"Apply trauma effect for {convertedPed.name} - {type}");
#endif

                if (showEffectMessage && !convertedPed.hasSpineDamage) {
                    if (convertedPed.isPlayer) {
                        sharedData.notifier.critical.QueueMessage(effect.PlayerMessage, Notifier.Color.YELLOW);
                    } else if (convertedPed.lastAggressor?.IsPlayer ?? false) {
                        string message = convertedPed.isMale ? effect.ManMessage : effect.WomanMessage;
                        sharedData.notifier.peds.QueueMessage(message);
                    }
                }

                effect.Apply(entity, bodyPart, ref convertedPed);
                traumas.activeEffects |= type;
                break;
            }
        }

        private void IterateTraumaEffects(EcsEntity entity, ref Traumas traumas, ref ConvertedPed convertedPed) {
            foreach ((Traumas.Effects type, BaseTraumaEffect action) in effects) {
                if (traumas.HasActive(type)) {
                    action.EveryFrame(entity, ref convertedPed);
                }
            }
        }

        private void CancelAllTraumaEffects(EcsEntity entity, ref Traumas traumas, ref ConvertedPed convertedPed) {
            foreach ((Traumas.Effects type, BaseTraumaEffect action) in effects) {
                if (traumas.HasActive(type)) {
                    action.Cancel(entity, ref convertedPed);
                }
            }

            ref Health health = ref healthStash.Get(entity, out bool hasHealth);
            foreach (EcsEntity traumaEntity in traumas.traumas) {
                if (hasHealth) {
                    health.DetachBleeding(traumaEntity);
                }

                if (!traumaEntity.IsNullOrDisposed()) {
                    World.RemoveEntity(traumaEntity);
                }
            }

            entity.RemoveComponent<Traumas>();
        }
    }
}