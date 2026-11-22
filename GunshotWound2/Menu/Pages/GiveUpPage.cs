namespace GunshotWound2.Menu.Pages {
    using Configs;
    using HealthFeature;

    public sealed class GiveUpPage : MenuPage {
        public GiveUpPage(SharedData sharedData)
                : base(sharedData, sharedData.localeConfig.MenuGiveUp, sharedData.localeConfig.MenuGiveUpDescription,
                       availableOnPause: false) {
            LocaleConfig locale = sharedData.localeConfig;
            AddButton(locale.MenuGiveUpConfirm,
                      () => HealthFeature.KillPlayer(sharedData, locale.GiveUpDeathReason),
                      locale.MenuGiveUpDescription);
        }
    }
}