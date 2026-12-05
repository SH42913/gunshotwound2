namespace GunshotWound2.InventoryFeature {
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Configs;

    public sealed class ItemRegistry {
        private Dictionary<string, ItemTemplate> templates = new(StringComparer.OrdinalIgnoreCase);

        public IEnumerable<ItemTemplate> Templates => templates.Values;

        public void Build(InventoryConfig inventoryConfig) {
            templates = inventoryConfig.Items.ToDictionary(x => x.key, StringComparer.OrdinalIgnoreCase);
        }

        public bool TryGet(string key, out ItemTemplate template) {
            if (string.IsNullOrEmpty(key)) {
                template = null;
                return false;
            }

            return templates.TryGetValue(key, out template);
        }
    }
}