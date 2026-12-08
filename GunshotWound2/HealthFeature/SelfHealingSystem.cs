namespace GunshotWound2.HealthFeature {
    using System;
    using Configs;
    using PedsFeature;
    using Scellecs.Morpeh;
    using TraumaFeature;

    public sealed class SelfHealingSystem : ILateSystem {
        private readonly SharedData sharedData;

        private Filter peds;
        private AspectFactory<PedWithHealth> pedWithHealthAspect;
        private Stash<Traumas> traumasStash;

        public EcsWorld World { get; set; }

        public SelfHealingSystem(SharedData sharedData) {
            this.sharedData = sharedData;
        }

        public void OnAwake() {
            peds = World.Filter.Extend<PedWithHealth>();
            pedWithHealthAspect = World.GetAspectFactory<PedWithHealth>();
            traumasStash = World.GetStash<Traumas>();
        }

        public void OnUpdate(float deltaTime) {
            foreach (EcsEntity entity in peds) {
                PedWithHealth aspect = pedWithHealthAspect.Get(entity);
                ref Health health = ref aspect.Health;
                if (health.isDead) {
                    continue;
                }

                if (health.HasBleedingWounds()) {
                    continue;
                }

                ref ConvertedPed convertedPed = ref aspect.Ped;
                SelfHealingSettings settings = convertedPed.isPlayer
                        ? sharedData.mainConfig.playerConfig.SelfHealing
                        : sharedData.mainConfig.pedsConfig.SelfHealing;

                int healingLimit = health.max;
                if (traumasStash.Has(entity)) {
                    int maxHealth = WoundConfig.ConvertHealthFromNative(health.max);
                    healingLimit = WoundConfig.ConvertHealthToNative((int)(settings.LimitWithTraumas * maxHealth));
                }

                if (convertedPed.thisPed.Health + health.diff < healingLimit) {
                    health.diff += settings.Rate * sharedData.deltaTime;
                }
            }
        }

        void IDisposable.Dispose() { }
    }
}