namespace GunshotWound2.PainFeature {
    using InventoryFeature;
    using Scellecs.Morpeh;

    public static class PainFeature {
        public static void Create(SystemsGroup systemsGroup, SharedData sharedData) {
            systemsGroup.AddSystem(new PainInitSystem(sharedData));
            systemsGroup.AddSystem(new PainGeneratingSystem(sharedData));
            systemsGroup.AddSystem(new PainChangeSystem(sharedData));

            sharedData.itemRegistry.Register(PainkillersItem.template);
            sharedData.inputListener.RegisterHotkey(sharedData.mainConfig.PainkillersSelfKey, () => PainkillersSelf(sharedData));
            sharedData.inputListener.RegisterHotkey(sharedData.mainConfig.PainkillersClosestKey,
                                                    () => PainkillersToClosestPed(sharedData));

#if DEBUG
            sharedData.cheatListener.Register("GSW_RANDOM_PAIN", () => {
                if (sharedData.TryGetPlayer(out EcsEntity playerEntity)) {
                    playerEntity.GetComponent<Pain>().diff += sharedData.random.Next(39, 42);
                }
            });
#endif
        }

        private static void PainkillersSelf(SharedData sharedData) {
            if (sharedData.TryGetPlayer(out EcsEntity playerEntity) && !playerEntity.GetComponent<Pain>().TooMuchPain()) {
                playerEntity.UseItemByKey(sharedData, PainkillersItem.KEY);
            }
        }

        private static void PainkillersToClosestPed(SharedData sharedData) {
            if (sharedData.TryGetPlayer(out EcsEntity playerEntity)
                && sharedData.TryGetClosestPedEntity(out _, out EcsEntity pedEntity)) {
                playerEntity.UseItemByKey(sharedData, PainkillersItem.KEY, pedEntity);
            }
        }
    }
}