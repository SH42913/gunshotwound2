namespace GunshotWound2.Menu.Pages {
    using Configs;
    using GTA;
    using LemonUI.Menus;
    using PlayerFeature;

    public sealed class MainMenuPage : MenuPage {
        private readonly NativeItem statusItem;
        private readonly NativeItem helmetItem;

        public MainMenuPage(SharedData sharedData) : base(sharedData, sharedData.localeConfig.MenuMainTitle) {
            LocaleConfig locale = sharedData.localeConfig;

            statusItem = AddButton(locale.MenuModStatus, sharedData.pauseService.TogglePause, locale.MenuModStatusDescription);
            AddPage(new ExaminePage(sharedData));
            AddPage(new InventoryPage(sharedData));
            helmetItem = AddButton(locale.MenuHelmet, ToggleHelmet, availableOnPause: false);
            AddPage(new GiveUpPage(sharedData));
            AddPage(new SettingsPage(sharedData));
            AddPage(new CheatsPage(sharedData));
            AddPage(new AboutPage(sharedData));
        }

        protected override void Refresh() {
            LocaleConfig locale = sharedData.localeConfig;
            statusItem.AltTitle = IsPaused ? locale.MenuModPaused : locale.MenuModWorking;

            if (!IsPaused) {
                helmetItem.Description = GetHelmetDescription(locale);
            }
        }

        private string GetHelmetDescription(LocaleConfig locale) {
            if (PlayerFeature.HasHelmet(Game.Player.Character)) {
                return locale.MenuHelmetRemoveDescription;
            }

            int helmetCost = sharedData.mainConfig.playerConfig.MoneyForHelmet;
            return string.Format(locale.MenuHelmetDescription, helmetCost.ToString());
        }

        private void ToggleHelmet() {
            PlayerFeature.ToggleHelmet(sharedData);
            Refresh();
        }
    }
}