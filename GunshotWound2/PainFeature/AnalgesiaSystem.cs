namespace GunshotWound2.PainFeature {
    using System;
    using HealthFeature;
    using PedsFeature;
    using Scellecs.Morpeh;
    using Utils;

    public sealed class AnalgesiaSystem : ILateSystem {
        private readonly SharedData sharedData;

        private Filter pedsWithPain;
        private Stash<ConvertedPed> pedStash;
        private Stash<Pain> painStash;
        private Stash<TotallyHealedEvent> totallyHealedStash;
        private Stash<PainkillersEffect> painkillersStash;

        public EcsWorld World { get; set; }

        public AnalgesiaSystem(SharedData sharedData) {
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
                if (totallyHealedStash.Has(entity)) {
                    continue;
                }

                ref Pain pain = ref painStash.Get(entity);
                bool wasTooMuch = pain.TooMuchPain();

                UpdateStressAnalgesia(ref pain, deltaTime);
                float analgesia = pain.stressAnalgesia;

                ref PainkillersEffect painkillersEffect = ref painkillersStash.Get(entity, out bool painkillersActive);
                if (painkillersActive) {
                    analgesia = CombineAnalgesia(analgesia, GetPainkillersAnalgesia(painkillersEffect));
                    UpdatePainkillersEffect(entity, ref painkillersEffect, deltaTime);
                }

                pain.analgesia = analgesia;

                if (!wasTooMuch && pain.TooMuchPain()) {
                    pain.EnsurePainOverflow();
                }
            }
        }

        void IDisposable.Dispose() { }

        private void UpdateStressAnalgesia(ref Pain pain, float deltaTime) {
            if (pain.stressAnalgesia <= 0f) {
                return;
            }

            float fadeTime = sharedData.mainConfig.woundConfig.StressAnalgesiaFadeTime;
            if (fadeTime <= 0f) {
                pain.stressAnalgesia = 0f;
            } else {
                pain.stressAnalgesia -= pain.stressAnalgesiaMax / fadeTime * deltaTime;
                pain.stressAnalgesia = Math.Max(pain.stressAnalgesia, 0f);
            }
        }

        private static float GetPainkillersAnalgesia(in PainkillersEffect painkillersEffect) {
            if (painkillersEffect.fadeTime <= 0f) {
                return painkillersEffect.painReduction;
            }

            float fade = MathHelpers.Clamp(painkillersEffect.remainingTime / painkillersEffect.fadeTime, 0f, 1f);
            return painkillersEffect.painReduction * fade;
        }

        private static float CombineAnalgesia(float a, float b) {
            return 1f - (1f - a) * (1f - b);
        }

        private void UpdatePainkillersEffect(EcsEntity entity, ref PainkillersEffect painkillersEffect, float deltaTime) {
            ref ConvertedPed convertedPed = ref pedStash.Get(entity);
            painkillersEffect.remainingTime -= deltaTime;
            if (painkillersEffect.remainingTime <= 0f) {
                painkillersEffect.effectIsActive = false;
                RefreshPlayerEffects(convertedPed, painkillersEffect);
                painkillersStash.Remove(entity);
#if DEBUG
                sharedData.logger.WriteInfo($"Painkillers effect has ended at {convertedPed.name}");
#endif
            } else if (!painkillersEffect.effectIsActive) {
                painkillersEffect.effectIsActive = true;
                RefreshPlayerEffects(convertedPed, painkillersEffect);
            }
        }

        private void RefreshPlayerEffects(in ConvertedPed convertedPed, in PainkillersEffect painkillersEffect) {
            if (convertedPed.isPlayer) {
                sharedData.cameraService.SetPainkillersEffect(painkillersEffect.effectIsActive);
            }
        }
    }
}