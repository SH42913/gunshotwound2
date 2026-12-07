// #define DEBUG_EVERY_FRAME

namespace GunshotWound2.PainFeature {
    using System;
    using Configs;
    using GTA;
    using HealthFeature;
    using HitDetection;
    using PedsFeature;
    using PlayerFeature;
    using Scellecs.Morpeh;
    using Utils;

    public sealed class PainChangeSystem : ILateSystem {
        private readonly SharedData sharedData;

        private Filter pedsWithPain;
        private Stash<ConvertedPed> pedStash;
        private Stash<Pain> painStash;
        private Stash<TotallyHealedEvent> totallyHealedStash;
        private Stash<PainkillersEffect> painkillersStash;

        public EcsWorld World { get; set; }

        public PainChangeSystem(SharedData sharedData) {
            this.sharedData = sharedData;
        }

        public void OnAwake() {
            pedsWithPain = World.Filter.With<ConvertedPed>().With<Pain>();
            pedStash = World.GetStash<ConvertedPed>();
            painStash = World.GetStash<Pain>();
            totallyHealedStash = World.GetStash<TotallyHealedEvent>();
            painkillersStash = World.GetStash<PainkillersEffect>();
        }

        public void OnUpdate(float deltaTime) {
            foreach (EcsEntity entity in pedsWithPain) {
                ref Pain pain = ref painStash.Get(entity);
                if (totallyHealedStash.Has(entity)) {
                    pain.Reset();
                    continue;
                }

                ref ConvertedPed convertedPed = ref pedStash.Get(entity);
                if (pain.diff > 0f) {
                    ApplyPain(entity, ref convertedPed, ref pain);
                } else if (pain.HasPain()) {
                    float painkillersRate = painkillersStash.Get(entity, out bool painkillersActive).painRecoveryRate;
                    RecoverPain(ref pain, painkillersActive ? painkillersRate : 0f, deltaTime);
                }
            }
        }

        void IDisposable.Dispose() { }

        private void ApplyPain(EcsEntity entity, ref ConvertedPed convertedPed, ref Pain pain) {
#if DEBUG && DEBUG_EVERY_FRAME
            sharedData.logger.WriteInfo($"Applying pain, current:{pain.amount} diff:{pain.diff}");
#endif

            if (convertedPed.isPlayer && PlayerEffects.InRampageScenarioUsedBy(convertedPed.thisPed)) {
                ReducePainDiffForRampage(ref pain);
#if DEBUG && DEBUG_EVERY_FRAME
                sharedData.logger.WriteInfo("Reduced pain due to Rampage");
#endif
            }

            bool wasTooMuch = pain.TooMuchPain();
            PlayPainEffects(entity, ref convertedPed, ref pain, wasTooMuch);

            float diff = pain.diff;
            pain.amount += diff;
            pain.diff = 0f;

            if (!wasTooMuch && pain.TooMuchPain()) {
                pain.EnsurePainOverflow();
            }

#if DEBUG && DEBUG_EVERY_FRAME
            sharedData.logger.WriteInfo($"Increased pain of {convertedPed.name} to {pain.amount}");
#endif
        }

        private void ReducePainDiffForRampage(ref Pain pain) {
            pain.diff = sharedData.mainConfig.playerConfig.RampagePainMult * pain.diff;
        }

        private static void RecoverPain(ref Pain pain, float painkillersRate, float deltaTime) {
            pain.amount -= painkillersRate * deltaTime;
            pain.amount -= pain.recoveryRate * deltaTime;
            pain.amount = Math.Max(pain.amount, 0f);
        }

        private void PlayPainEffects(EcsEntity entity, ref ConvertedPed convertedPed, ref Pain pain, bool isTooMuchPain) {
            if (convertedPed.hasSpineDamage) {
                return;
            }

            Ped ped = convertedPed.thisPed;
            if (!ped.IsValid()) {
                return;
            }

            int painAnimIndex = sharedData.random.Next(1, 7);
            PedEffects.PlayFacialAnim(ped, $"pain_{painAnimIndex.ToString()}", convertedPed.isMale);

            WoundConfig woundConfig = sharedData.mainConfig.woundConfig;
            float painfulThreshold = woundConfig.PainfulWoundPercent * pain.max;
            if (!isTooMuchPain && pain.diff >= painfulThreshold) {
#if DEBUG
                sharedData.logger.WriteInfo($"Painful wound {pain.diff.ToString("F")} at {convertedPed.name}");
#endif

                ped.PlayAmbientSpeech("PAIN_RAPIDS", SpeechModifier.ForceShouted);
                if (woundConfig.RagdollOnPainfulWound) {
                    convertedPed.RequestRagdoll(timeInMs: 1500);
                }

                ref PedHitData hitData = ref entity.GetComponent<PedHitData>(out bool hasHitData);
                if (convertedPed.isPlayer) {
                    sharedData.cameraService.PlayPainfulWoundEffect();
                } else if (hasHitData && hitData.bodyPart.IsValid && hitData.bodyPart.IsRightArm()) {
                    World.GetRequest<WeaponDropRequest>().Publish(new WeaponDropRequest {
                        target = entity,
                    }, allowNextFrame: true);
                }
            }
        }
    }
}