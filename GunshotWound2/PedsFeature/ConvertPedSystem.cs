namespace GunshotWound2.PedsFeature {
    using System;
    using Configs;
    using GTA;
    using Scellecs.Morpeh;
    using Services;
    using Utils;

    public sealed class ConvertPedSystem : ISystem {
        private readonly SharedData sharedData;
        private Filter justConverted;

        public EcsWorld World { get; set; }

        public ConvertPedSystem(SharedData sharedData) {
            this.sharedData = sharedData;
        }

        public void OnAwake() {
            justConverted = World.Filter.With<JustConvertedEvent>();
        }

        void IDisposable.Dispose() { }

        public void OnUpdate(float deltaTime) {
            foreach (EcsEntity entity in justConverted) {
                entity.RemoveComponent<JustConvertedEvent>();
            }

            WorldService worldService = sharedData.worldService;
            while (worldService.TryGetToConvert(out Ped pedToConvert)) {
                if (!pedToConvert.IsValid()) {
                    continue;
                }

                if (worldService.IsConverted(pedToConvert) || pedToConvert.IsDead) {
                    continue;
                }

                EcsEntity newEntity = World.CreateEntity();

                ref ConvertedPed convertedPed = ref newEntity.AddComponent<ConvertedPed>();
                convertedPed.thisPed = pedToConvert;
                convertedPed.isMale = pedToConvert.Gender == Gender.Male;
                convertedPed.defaultMaxHealth = pedToConvert.MaxHealth;
                convertedPed.name = $"Ped_{pedToConvert.Handle.ToString()}";

                PedsConfig pedsConfig = sharedData.mainConfig.pedsConfig;
                convertedPed.combatPerformanceMult = 1f;
                convertedPed.accuracyBase = -1;
                convertedPed.shootRateBase = -1;

                pedToConvert.SetCombatAttribute(CombatAttributes.AlwaysFight, false);
                pedToConvert.SetCombatAttribute(CombatAttributes.WillDragInjuredPedsToSafety, true);

                PedEffects.SetDisableHighFallDeath(pedToConvert, true);

                if (pedsConfig.DontActivateRagdollFromBulletImpact) {
                    pedToConvert.SetConfigFlag(PedConfigFlagToggles.DontActivateRagdollFromBulletImpact, true);
                }

                worldService.AddConverted(pedToConvert, newEntity);
                newEntity.AddComponent<JustConvertedEvent>();

#if PED_BLIPS
                convertedPed.customBlip = pedToConvert.AddBlip();
                convertedPed.customBlip.Scale = 0.3f;
#endif
            }
        }
    }
}