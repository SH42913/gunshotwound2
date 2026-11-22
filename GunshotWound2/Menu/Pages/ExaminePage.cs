namespace GunshotWound2.Menu.Pages {
    using Configs;
    using LemonUI.Menus;
    using PedsFeature;
    using PlayerFeature;

    public sealed class ExaminePage : MenuPage {
        private readonly NativeItem closestPedItem;

        public ExaminePage(SharedData sharedData)
                : base(sharedData, sharedData.localeConfig.MenuExamine, sharedData.localeConfig.MenuExamineDescription,
                       availableOnPause: false) {
            LocaleConfig locale = sharedData.localeConfig;
            AddButton(locale.MenuExamineSelf, () => PlayerFeature.CheckPlayer(sharedData));
            closestPedItem = AddButton(locale.MenuExamineClosest, () => PedsFeature.CheckClosestPed(sharedData));
        }

        protected override void Refresh() {
            bool hasClosestPed = sharedData.TryGetClosestPedEntity(out _, out _);
            closestPedItem.Enabled = hasClosestPed;
            closestPedItem.Description = hasClosestPed ? string.Empty : sharedData.localeConfig.MenuNoClosestPed;
        }
    }
}