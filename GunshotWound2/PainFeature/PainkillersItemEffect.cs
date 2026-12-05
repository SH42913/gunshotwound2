namespace GunshotWound2.PainFeature {
    using Configs;
    using InventoryFeature;
    using Scellecs.Morpeh;

    public sealed class PainkillersItemEffect : IItemEffect {
        public bool CanUse(in ItemUseContext context, out string message) {
            message = null;
            return true;
        }

        public string OnStart(in ItemUseContext context) {
            return context.sharedData.localeConfig.YouTryToUsePainkillers;
        }

        public void ApplyEffect(in ItemUseContext context, out string successMessage) {
            Apply(context.sharedData, context.target);
            successMessage = context.sharedData.localeConfig.PainkillersSuccess;
        }

        private static void Apply(SharedData sharedData, EcsEntity target) {
            InventoryConfig inventoryConfig = sharedData.mainConfig.inventoryConfig;
            target.SetComponent(new PainkillersEffect {
                rate = inventoryConfig.PainkillersRate,
                remainingTime = inventoryConfig.PainkillersDuration,
            });
        }
    }
}