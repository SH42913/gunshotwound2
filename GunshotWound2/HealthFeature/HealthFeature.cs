namespace GunshotWound2.HealthFeature {
    using GTA;
    using InventoryFeature;
    using Scellecs.Morpeh;

    public static class HealthFeature {
        public static void Create(EcsWorld world, SystemsGroup systemsGroup, SharedData sharedData) {
            systemsGroup.AddSystem(new TotalHealCheckSystem(sharedData));
            systemsGroup.AddSystem(new HealthInitSystem(sharedData));
            systemsGroup.AddSystem(new SelfHealingSystem(sharedData));
            systemsGroup.AddSystem(new HealthChangeSystem(sharedData));
            systemsGroup.AddSystem(new BleedingSystem(sharedData));
            systemsGroup.AddSystem(new BleedingFxSystem(sharedData));
            systemsGroup.AddSystem(new BloodPoolFxSystem(sharedData));

            sharedData.itemRegistry.Register(BandageItem.template);
            sharedData.inputListener.RegisterHotkey(sharedData.mainConfig.BandagesSelfKey, () => BandageSelf(sharedData));
            sharedData.inputListener.RegisterHotkey(sharedData.mainConfig.BandagesClosestKey, () => BandageClosestPed(sharedData));

            sharedData.inputListener.RegisterHotkey(sharedData.mainConfig.HealKey, () => {
                Ped ped = Game.Player.Character;
                ped.Health = ped.MaxHealth;
            });

            sharedData.inputListener.RegisterHotkey(sharedData.mainConfig.DeathKey,
                                                    () => KillPlayer(sharedData, sharedData.localeConfig.GiveUpDeathReason));

#if DEBUG
            sharedData.cheatListener.Register("GSW_TEST_BLEED", () => {
                if (sharedData.TryGetPlayer(out EcsEntity playerEntity)) {
                    ref Bleeding bleeding = ref world.CreateEntity().AddComponent<Bleeding>();
                    bleeding.target = playerEntity;
                    bleeding.severity = 0.1f;
                    bleeding.name = "TEST";
                }
            });
#endif

            sharedData.cheatListener.Register("GSW_KILL_PLAYER", () => KillPlayer(sharedData, "GSW_KILL_PLAYER"));
        }

        public static void KillPlayer(SharedData sharedData, string reason) {
            if (sharedData.TryGetPlayer(out EcsEntity playerEntity)) {
                playerEntity.GetComponent<Health>().InstantKill(reason);
            }
        }

        private static void BandageSelf(SharedData sharedData) {
            if (sharedData.TryGetPlayer(out EcsEntity playerEntity)) {
                playerEntity.UseItemByKey(sharedData, BandageItem.KEY);
            }
        }

        private static void BandageClosestPed(SharedData sharedData) {
            if (sharedData.TryGetPlayer(out EcsEntity playerEntity)
                && sharedData.TryGetClosestPedEntity(out _, out EcsEntity pedEntity)) {
                playerEntity.UseItemByKey(sharedData, BandageItem.KEY, pedEntity);
            }
        }

        public static float CalculateSeverityOfAllBleedingWounds(EcsEntity entity) {
            ref Health health = ref entity.GetComponent<Health>(out bool exist);
            if (!exist || !health.HasBleedingWounds()) {
                return 0f;
            }

            var totalSeverity = 0f;
            Stash<Bleeding> bleedingStash = entity.world.GetStash<Bleeding>();
            foreach (EcsEntity woundEntity in health.bleedingWounds) {
                totalSeverity += bleedingStash.Get(woundEntity).severity;
            }

            return totalSeverity;
        }
    }
}