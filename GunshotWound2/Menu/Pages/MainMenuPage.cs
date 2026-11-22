namespace GunshotWound2.Menu.Pages {
    using Configs;
    using GTA;
    using Model;
    using PlayerFeature;

    public sealed class MainMenuPage : IMenuPage {
        private readonly SharedData sharedData;
        private readonly MenuService menuService;
        private readonly ExaminePage examinePage;
        private readonly GiveUpPage giveUpPage;
        private readonly CheatsPage cheatsPage;
        private readonly AboutPage aboutPage;

        public string Title => sharedData.localeConfig.MenuMainTitle;

        public MainMenuPage(SharedData sharedData, MenuService menuService) {
            this.sharedData = sharedData;
            this.menuService = menuService;
            examinePage = new ExaminePage(sharedData);
            giveUpPage = new GiveUpPage(sharedData);
            cheatsPage = new CheatsPage(sharedData);
            aboutPage = new AboutPage(sharedData);
        }

        public void Build(IMenuBuilder builder) {
            LocaleConfig locale = sharedData.localeConfig;
            bool isPaused = sharedData.pauseService.State;

            builder.AddButton(locale.MenuModStatus,
                              locale.MenuModStatusDescription,
                              sharedData.pauseService.TogglePause,
                              rightLabel: isPaused ? locale.MenuModPaused : locale.MenuModWorking);

            string pausedDescription = locale.MenuUnavailableOnPause;
            builder.AddSubmenu(examinePage,
                               isPaused ? pausedDescription : locale.MenuExamineDescription,
                               enabled: !isPaused);

            builder.AddButton(locale.MenuHelmet,
                              isPaused ? pausedDescription : GetHelmetDescription(locale),
                              ToggleHelmet,
                              enabled: !isPaused);

            builder.AddSubmenu(giveUpPage,
                               isPaused ? pausedDescription : locale.MenuGiveUpDescription,
                               enabled: !isPaused);

            builder.AddSubmenu(cheatsPage,
                               isPaused ? pausedDescription : locale.MenuCheatsDescription,
                               enabled: !isPaused);

            builder.AddSubmenu(aboutPage, locale.MenuAboutDescription);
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
            menuService.Refresh();
        }
    }
}