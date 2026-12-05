namespace GunshotWound2.InventoryFeature {
    using Utils;

    public interface IItemEffect {
        void Validate(string itemName, ILogger logger);
        bool CanUse(in ItemUseContext context, out string message);
        string OnStart(in ItemUseContext context);
        void ApplyEffect(in ItemUseContext context, out string successMessage);
    }
}