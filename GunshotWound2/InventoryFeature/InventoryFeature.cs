namespace GunshotWound2.InventoryFeature {
    using Scellecs.Morpeh;

    public static class InventoryFeature {
        private const string FREE_ITEM_CHEAT_PREFIX = "GSW_FREE_";
        private const int FREE_ITEM_CHEAT_MIN_COUNT = 1;
        private const int FREE_ITEM_CHEAT_MAX_COUNT = 5;

        public static void Create(SystemsGroup systemsGroup, SharedData sharedData) {
            systemsGroup.AddSystem(new InventoryInitSystem(sharedData));
            systemsGroup.AddSystem(new AddItemSystem(sharedData));
            systemsGroup.AddSystem(new InventoryUseSystem(sharedData));

            sharedData.itemRegistry.Build(sharedData.mainConfig.inventoryConfig);
            RegisterFreeItemCheats(sharedData);
        }

        private static void RegisterFreeItemCheats(SharedData sharedData) {
            foreach (ItemTemplate template in sharedData.itemRegistry.Templates) {
                string key = template.key;
                sharedData.cheatListener.Register(FREE_ITEM_CHEAT_PREFIX + key.ToUpperInvariant(), () => {
                    if (sharedData.TryGetPlayer(out EcsEntity playerEntity)) {
                        int count = sharedData.random.Next(FREE_ITEM_CHEAT_MIN_COUNT, FREE_ITEM_CHEAT_MAX_COUNT + 1);
                        playerEntity.world.GetRequest<AddItemRequest>().Publish(new AddItemRequest {
                            target = playerEntity,
                            items = [(key, count),],
                        });
                    }
                });
            }
        }
    }
}