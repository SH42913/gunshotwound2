// #define DEBUG_EVERY_FRAME

namespace GunshotWound2.HealthFeature {
    using System;
    using System.Collections.Generic;
    using GTA;
    using PedsFeature;
    using Scellecs.Morpeh;
    using TraumaFeature;

    public sealed class BleedingSystem : ILateSystem {
        private readonly SharedData sharedData;

        private Stash<Bleeding> bleedingStash;
        private Stash<ConvertedPed> pedsStash;
        private Stash<Health> healthStash;
        private Stash<TraumaInfo> traumaInfoStash;

        private Filter bleedingWounds;
        private Filter peds;
        private Filter totallyHealedPeds;
        private AspectFactory<PedWithHealth> pedWithHealthAspect;

        public BleedingSystem(SharedData sharedData) {
            this.sharedData = sharedData;
        }

        public EcsWorld World { get; set; }

        public void OnAwake() {
            bleedingStash = World.GetStash<Bleeding>();
            healthStash = World.GetStash<Health>();
            pedsStash = World.GetStash<ConvertedPed>();
            traumaInfoStash = World.GetStash<TraumaInfo>();

            bleedingWounds = World.Filter.With<Bleeding>();
            peds = World.Filter.Extend<PedWithHealth>();
            totallyHealedPeds = World.Filter.Extend<PedWithHealth>().With<TotallyHealedEvent>();
            pedWithHealthAspect = World.GetAspectFactory<PedWithHealth>();
        }

        public void OnUpdate(float deltaTime) {
            CleanWoundsIfTotallyHealed();
            UpdateBleedingWounds(deltaTime);
            RefreshBleedingToBandage();
        }

        void IDisposable.Dispose() { }

        private void CleanWoundsIfTotallyHealed() {
            var needCommitWorld = false;
            foreach (EcsEntity entity in totallyHealedPeds) {
                ref Health health = ref pedWithHealthAspect.Get(entity).Health;
                if (!health.HasBleedingWounds()) {
                    continue;
                }

                foreach (EcsEntity woundEntity in health.bleedingWounds) {
                    if (!woundEntity.IsNullOrDisposed()) {
                        DestroyBleeding(woundEntity);
                    }
                }

                health.bleedingWounds.Clear();
                health.bleedingToBandage = null;
                health.mostDangerousBleeding = null;
                needCommitWorld = true;
#if DEBUG
                sharedData.logger.WriteInfo($"Cleaned up bleeding wounds for {pedsStash.Get(entity).name}");
#endif
            }

            if (needCommitWorld) {
                World.Commit();
            }
        }

        private void UpdateBleedingWounds(float deltaTime) {
            foreach (EcsEntity entity in bleedingWounds) {
                ref Bleeding bleeding = ref bleedingStash.Get(entity);
                if (bleeding.target.IsNullOrDisposed()) {
                    DestroyBleeding(entity);
                    continue;
                }

                ref ConvertedPed convertedPed = ref pedsStash.Get(bleeding.target);
                ref Health health = ref healthStash.Get(bleeding.target, out bool hasHealth);
                if (!hasHealth) {
                    sharedData.logger.WriteWarning($"Can't update bleeding {bleeding.name} at {convertedPed.name}");
                    DestroyBleeding(entity);
                    continue;
                }

                if (health.isDead) {
                    health.DetachBleeding(entity);
                    DestroyBleeding(entity);
                    continue;
                }

                if (!bleeding.isProcessed) {
                    ProcessBleeding(entity, ref bleeding, ref health);
#if DEBUG
                    sharedData.logger.WriteInfo($"Bleeding {bleeding.name} at {convertedPed.name} was processed");
#endif
                }

                if (bleeding.severity <= 0f) {
#if DEBUG
                    sharedData.logger.WriteInfo($"Bleeding {bleeding.name} at {convertedPed.name} was healed");
#endif
                    health.DetachBleeding(entity);
                    DestroyBleeding(entity);
                    continue;
                }

                health.DealDamage(bleeding.severity * deltaTime);

                if (!bleeding.isInternal) {
                    bleeding.severity -= health.bleedingHealRate * deltaTime;
                }
            }
        }

        private void DestroyBleeding(EcsEntity entity) {
            if (traumaInfoStash.Has(entity)) {
                bleedingStash.Remove(entity);
            } else {
                World.RemoveEntity(entity);
            }
        }

        private void ProcessBleeding(EcsEntity entity, ref Bleeding bleeding, ref Health health) {
            health.bleedingWounds ??= new HashSet<EcsEntity>(4);
            health.bleedingWounds.Add(entity);
            health.bleedingToBandage = null;
            bleeding.isProcessed = true;
            bleeding.processedTime = Game.GameTime;
        }

        private void RefreshBleedingToBandage() {
            foreach (EcsEntity pedEntity in peds) {
                ref Health health = ref pedWithHealthAspect.Get(pedEntity).Health;
                if (health.bleedingToBandage.IsNullOrDisposed()) {
                    DetectBleedingToBandage(pedEntity, ref health);
                }
            }
        }

        private void DetectBleedingToBandage(EcsEntity pedEntity, ref Health health) {
            if (!health.HasBleedingWounds()) {
                return;
            }

            (EcsEntity ent, float severity) mostDangerWound = default;
            (EcsEntity ent, float severity) woundToBandage = default;
            foreach (EcsEntity entity in health.bleedingWounds) {
                ref Bleeding bleeding = ref bleedingStash.Get(entity);

                if (mostDangerWound.ent.IsNullOrDisposed() || bleeding.severity > mostDangerWound.severity) {
                    mostDangerWound.ent = entity;
                    mostDangerWound.severity = bleeding.severity;
                }

                bool ableToBandage = !bleeding.isInternal;
                if (ableToBandage && (woundToBandage.ent.IsNullOrDisposed() || bleeding.severity > woundToBandage.severity)) {
                    woundToBandage.ent = entity;
                    woundToBandage.severity = bleeding.severity;
                }
            }

            health.mostDangerousBleeding = mostDangerWound.ent;
            health.bleedingToBandage = woundToBandage.ent;
#if DEBUG
            if (!woundToBandage.ent.IsNullOrDisposed()) {
                string pedName = pedEntity.GetComponent<ConvertedPed>().name;
                string woundName = woundToBandage.ent.GetComponent<Bleeding>().name;
                sharedData.logger.WriteInfo($"Updated bleedingToBandage for {pedName} to {woundName}");
            }
#endif
        }
    }
}