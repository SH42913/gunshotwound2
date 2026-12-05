namespace GunshotWound2.InventoryFeature {
    using HealthFeature;
    using PainFeature;
    using Scellecs.Morpeh;

    public static class InventoryFeature {
        public delegate bool ItemAction(SharedData sharedData, EcsEntity owner, EcsEntity target, out string message);

        public static void Create(SystemsGroup systemsGroup, SharedData sharedData) {
            systemsGroup.AddSystem(new InventoryInitSystem(sharedData));
            systemsGroup.AddSystem(new AddItemSystem(sharedData));
            systemsGroup.AddSystem(new InventoryUseSystem(sharedData));

#if DEBUG
#endif
        }

        public static bool TryGetTemplate(string key, out ItemTemplate template) {
            switch (key) {
                case BandageItem.KEY:
                    template = BandageItem.template;
                    return true;
                case PainkillersItem.KEY:
                    template = PainkillersItem.template;
                    return true;
                default:
                    template = default;
                    return false;
            }
        }
    }
}