namespace GunshotWound2.Menu.Pages {
    using Configs;

    public sealed class AboutPage : MenuPage {
        private const string GITHUB_URL = "https://github.com/SH42913/gunshotwound2";
        private const string DISCORD_URL = "https://discord.gg/NSsw7cYhUR";
        private const string SUPPORT_URLS = "https://patreon.com/SH42913 | https://boosty.to/sh42913";

        public AboutPage(SharedData sharedData) : base(sharedData, sharedData.localeConfig.MenuAbout,
                                                       sharedData.localeConfig.MenuAboutDescription) {
            LocaleConfig locale = sharedData.localeConfig;
            AddLabel(locale.MenuAboutVersion, altTitle: ModInfo.VERSION);
            AddLabel(locale.MenuAboutAuthor, altTitle: ModInfo.AUTHOR);
            AddLabel(locale.MenuAboutTranslation, altTitle: locale.TranslationAuthor);

            AddLabel(locale.MenuAboutGithub, GITHUB_URL);
            AddLabel(locale.MenuAboutDiscord, DISCORD_URL);
            AddLabel(locale.MenuAboutSupport, SUPPORT_URLS);
        }
    }
}