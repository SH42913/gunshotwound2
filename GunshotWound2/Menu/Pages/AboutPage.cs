namespace GunshotWound2.Menu.Pages {
    using System.Reflection;
    using Configs;

    public sealed class AboutPage : MenuPage {
        private const string AUTHOR = "SH42913";
        private const string GITHUB_URL = "https://github.com/SH42913/gunshotwound2";
        private const string DISCORD_URL = "https://discord.gg/NSsw7cYhUR";
        private const string SUPPORT_URLS = "https://patreon.com/SH42913 | https://boosty.to/sh42913";

        private static readonly string VERSION = Assembly.GetExecutingAssembly().GetName().Version.ToString();

        public AboutPage(SharedData sharedData) : base(sharedData, sharedData.localeConfig.MenuAbout,
                                                       sharedData.localeConfig.MenuAboutDescription) {
            LocaleConfig locale = sharedData.localeConfig;
            AddLabel(locale.MenuAboutVersion, altTitle: VERSION);
            AddLabel(locale.MenuAboutAuthor, altTitle: AUTHOR);
            AddLabel(locale.MenuAboutTranslation, altTitle: locale.TranslationAuthor ?? "GSW2-community");

            AddLabel(locale.MenuAboutGithub, GITHUB_URL);
            AddLabel(locale.MenuAboutDiscord, DISCORD_URL);
            AddLabel(locale.MenuAboutSupport, SUPPORT_URLS);
        }
    }
}