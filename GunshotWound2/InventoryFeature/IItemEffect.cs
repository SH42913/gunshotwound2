namespace GunshotWound2.InventoryFeature {
    public interface IItemEffect {
        bool CanUse(in ItemUseContext context, out string message);
        string OnStart(in ItemUseContext context);
        void ApplyEffect(in ItemUseContext context, out string successMessage);
    }
}