namespace GunshotWound2.InventoryFeature {
    public readonly struct ItemUseContext {
        public readonly SharedData sharedData;
        public readonly ItemTemplate item;
        public readonly EcsEntity owner;
        public readonly EcsEntity target;
        public readonly bool isInProgress;

        public bool IsSelfUse => owner == target;

        public ItemUseContext(SharedData sharedData, ItemTemplate item, EcsEntity owner, EcsEntity target, bool isInProgress) {
            this.sharedData = sharedData;
            this.item = item;
            this.owner = owner;
            this.target = target;
            this.isInProgress = isInProgress;
        }
    }
}