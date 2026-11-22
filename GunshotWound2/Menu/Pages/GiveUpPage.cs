namespace GunshotWound2.Menu.Pages {
    using Configs;
    using HealthFeature;
    using Model;

    public sealed class GiveUpPage : IMenuPage {
        private readonly SharedData sharedData;

        public string Title => sharedData.localeConfig.MenuGiveUp;

        public GiveUpPage(SharedData sharedData) {
            this.sharedData = sharedData;
        }

        public void Build(IMenuBuilder builder) {
            LocaleConfig locale = sharedData.localeConfig;

            bool isPaused = sharedData.pauseService.State;
            builder.AddButton(locale.MenuGiveUpConfirm,
                              isPaused ? locale.MenuUnavailableOnPause : locale.MenuGiveUpDescription,
                              () => HealthFeature.KillPlayer(sharedData, locale.GiveUpDeathReason),
                              enabled: !isPaused);
        }
    }
}