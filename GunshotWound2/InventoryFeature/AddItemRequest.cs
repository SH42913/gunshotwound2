namespace GunshotWound2.InventoryFeature {
    using System;
    using Scellecs.Morpeh;

    [Serializable]
    public struct AddItemRequest : IRequestData {
        public EcsEntity target;
        public (ItemTemplate item, int count)[] items;
    }
}