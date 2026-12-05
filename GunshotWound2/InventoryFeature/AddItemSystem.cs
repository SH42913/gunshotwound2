namespace GunshotWound2.InventoryFeature {
    using System;
    using PedsFeature;
    using Scellecs.Morpeh;
    using Utils;

    public sealed class AddItemSystem : ILateSystem {
        private readonly SharedData sharedData;
        private Request<AddItemRequest> addItemRequest;
        private Stash<Inventory> inventoryStash;
        private Stash<ConvertedPed> pedStash;

        public EcsWorld World { get; set; }

        public AddItemSystem(SharedData sharedData) {
            this.sharedData = sharedData;
        }

        public void OnAwake() {
            addItemRequest = World.GetRequest<AddItemRequest>();
            inventoryStash = World.GetStash<Inventory>();
            pedStash = World.GetStash<ConvertedPed>();
        }

        public void OnUpdate(float deltaTime) {
            foreach (AddItemRequest request in addItemRequest.Consume()) {
                EcsEntity entity = request.target;
                if (entity.IsNullOrDisposed()) {
                    continue;
                }

                ref Inventory inventory = ref inventoryStash.Get(entity, out bool hasInventory);
                if (!hasInventory) {
                    continue;
                }

                ref ConvertedPed convertedPed = ref pedStash.Get(entity, out bool hasPed);
                if (!hasPed) {
                    continue;
                }

                bool isPlayer = convertedPed.isPlayer;
                foreach ((string key, int count) in request.items) {
                    if (!InventoryFeature.TryGetTemplate(key, out ItemTemplate item)) {
                        sharedData.logger.WriteError($"There's no item template with key {key}");
                        continue;
                    }

                    if (TryAddItem(ref inventory, item, count) && isPlayer) {
                        string itemCountString = item.GetPluralTranslation(sharedData.localeConfig, count);
                        string notification = $"{sharedData.localeConfig.FoundItems} {itemCountString}";
                        sharedData.notifier.info.QueueMessage(notification, Notifier.Color.GREEN);
                    }
                }
            }
        }

        void IDisposable.Dispose() { }

        private bool TryAddItem(ref Inventory inventory, ItemTemplate item, int count) {
            if (!inventory.TryAdd(item, count)) {
                return false;
            }

#if DEBUG
            int totalAmount = inventory.AmountOf(item);
            sharedData.logger.WriteInfo($"Added {count} of {item.key} to "
                                        + $"Inventory of {inventory.modelHash}, "
                                        + $"total count = {totalAmount}");
#endif
            return true;
        }
    }
}