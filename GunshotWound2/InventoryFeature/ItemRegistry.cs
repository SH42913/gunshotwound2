namespace GunshotWound2.InventoryFeature {
    using System;
    using System.Collections.Generic;

    public sealed class ItemRegistry {
        private readonly List<ItemTemplate> templates = new(capacity: 4);

        public IReadOnlyList<ItemTemplate> Templates => templates;

        public void Register(ItemTemplate template) {
            if (template == null) {
                throw new ArgumentNullException(nameof(template));
            }

            if (TryGet(template.key, out _)) {
                throw new ArgumentException($"Item with key {template.key} is already registered");
            }

            templates.Add(template);
        }

        public bool TryGet(string key, out ItemTemplate template) {
            foreach (ItemTemplate registered in templates) {
                if (registered.key == key) {
                    template = registered;
                    return true;
                }
            }

            template = null;
            return false;
        }
    }
}