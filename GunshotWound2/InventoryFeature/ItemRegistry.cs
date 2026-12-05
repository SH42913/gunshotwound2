namespace GunshotWound2.InventoryFeature {
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Configs;

    public sealed class ItemRegistry {
        private Dictionary<string, ItemTemplate> templates = new(StringComparer.OrdinalIgnoreCase);

        public IEnumerable<ItemTemplate> Templates => templates.Values;

        public (ItemTemplate item, int count)[] DefaultLoadout { get; private set; } = [];
        public (ItemTemplate item, int count)[] MedkitLoadout { get; private set; } = [];
        public (ItemTemplate item, int count)[] EmergencyVehicleLoadout { get; private set; } = [];

        public void Build(InventoryConfig inventoryConfig) {
            templates = inventoryConfig.Items.ToDictionary(x => x.key, StringComparer.OrdinalIgnoreCase);
            DefaultLoadout = ResolveLoadout(inventoryConfig.DefaultLoadout);
            MedkitLoadout = ResolveLoadout(inventoryConfig.MedkitLoadout);
            EmergencyVehicleLoadout = ResolveLoadout(inventoryConfig.EmergencyVehicleLoadout);
        }

        public bool TryGet(string key, out ItemTemplate template) {
            if (string.IsNullOrEmpty(key)) {
                template = null;
                return false;
            }

            return templates.TryGetValue(key, out template);
        }

        private (ItemTemplate item, int count)[] ResolveLoadout(in InventoryConfig.Loadout loadout) {
            return loadout.items.Select(x => (templates[x.Key], x.Count)).ToArray();
        }
    }
}