namespace GunshotWound2.InventoryFeature {
    using System;
    using System.Collections.Generic;
    using Scellecs.Morpeh;

    [Serializable]
    public struct Inventory : IComponent {
        public List<(ItemTemplate template, int count)> items;
        public int modelHash;
    }

    public static class InventoryExtensions {
        public static int AmountOf(this in Inventory inventory, ItemTemplate itemTemplate) {
            return itemTemplate != null ? inventory.AmountOf(itemTemplate.key) : 0;
        }

        public static int AmountOf(this in Inventory inventory, string itemKey) {
            int index = inventory.IndexOf(itemKey);
            return index >= 0 ? inventory.items[index].count : 0;
        }

        public static bool Has(this in Inventory inventory, ItemTemplate itemTemplate) {
            return inventory.AmountOf(itemTemplate) > 0;
        }

        public static bool Has(this in Inventory inventory, string itemKey) {
            return inventory.AmountOf(itemKey) > 0;
        }

        public static void UseItemByKey(this EcsEntity owner,
                                        SharedData sharedData,
                                        string itemKey,
                                        EcsEntity target = null,
                                        bool instant = false) {
            if (owner.IsNullOrDisposed() || !owner.Has<Inventory>()) {
                return;
            }

            if (sharedData.itemRegistry.TryGet(itemKey, out ItemTemplate item)) {
                owner.world.GetRequest<UseItemRequest>().Publish(new UseItemRequest {
                    owner = owner,
                    item = item,
                    target = target,
                    instant = instant,
                });
            } else {
                sharedData.logger.WriteError($"There's no item template with key {itemKey}");
            }
        }

        public static bool TryAdd(this ref Inventory inventory, ItemTemplate itemTemplate, int amount) {
            if (itemTemplate == null || amount < 1) {
                return false;
            }

            int index = inventory.IndexOf(itemTemplate.key);
            if (index >= 0) {
                (ItemTemplate template, int count) = inventory.items[index];
                inventory.items[index] = (template, count + amount);
            } else {
                inventory.items.Add((itemTemplate, amount));
            }

            return true;
        }

        public static bool Consume(this ref Inventory inventory, ItemTemplate itemTemplate, int amount = 1) {
            if (itemTemplate == null) {
                return false;
            }

            int index = inventory.IndexOf(itemTemplate.key);
            if (index < 0) {
                return false;
            }

            (ItemTemplate template, int count) = inventory.items[index];
            if (count < amount) {
                return false;
            }

            int newAmount = count - amount;
            if (newAmount <= 0) {
                inventory.items.RemoveAt(index);
            } else {
                inventory.items[index] = (template, newAmount);
            }

            return true;
        }

        private static int IndexOf(this in Inventory inventory, string itemKey) {
            if (inventory.items == null) {
                return -1;
            }

            for (var i = 0; i < inventory.items.Count; i++) {
                if (string.Equals(inventory.items[i].template.key, itemKey, StringComparison.OrdinalIgnoreCase)) {
                    return i;
                }
            }

            return -1;
        }
    }
}