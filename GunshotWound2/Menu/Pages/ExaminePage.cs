namespace GunshotWound2.Menu.Pages {
    using Configs;
    using Model;
    using PedsFeature;
    using PlayerFeature;

    public sealed class ExaminePage : IMenuPage {
        private readonly SharedData sharedData;

        public string Title => sharedData.localeConfig.MenuExamine;

        public ExaminePage(SharedData sharedData) {
            this.sharedData = sharedData;
        }

        public void Build(IMenuBuilder builder) {
            LocaleConfig locale = sharedData.localeConfig;
            builder.AddButton(locale.MenuExamineSelf, null, () => PlayerFeature.CheckPlayer(sharedData));

            bool hasClosestPed = sharedData.TryGetClosestPedEntity(out _, out _);
            builder.AddButton(locale.MenuExamineClosest,
                              hasClosestPed ? null : locale.MenuNoClosestPed,
                              () => PedsFeature.CheckClosestPed(sharedData),
                              enabled: hasClosestPed);
        }
    }
}