namespace GunshotWound2.Menu.Pages {
    using System.Reflection;
    using Configs;
    using Model;

    public sealed class AboutPage : IMenuPage {
        private const string AUTHOR = "SH42913";
        private const string GITHUB_URL = "https://github.com/SH42913/gunshotwound2";
        private const string DISCORD_URL = "https://discord.gg/NSsw7cYhUR";
        private const string SUPPORT_URLS = "https://patreon.com/SH42913 | https://boosty.to/sh42913";

        private static readonly string VERSION = Assembly.GetExecutingAssembly().GetName().Version.ToString();

        private readonly SharedData sharedData;

        public string Title => sharedData.localeConfig.MenuAbout;

        public AboutPage(SharedData sharedData) {
            this.sharedData = sharedData;
        }

        public void Build(IMenuBuilder builder) {
            LocaleConfig locale = sharedData.localeConfig;
            builder.AddLabel(locale.MenuAboutVersion, rightLabel: VERSION);
            builder.AddLabel(locale.MenuAboutAuthor, rightLabel: AUTHOR);
            builder.AddLabel(locale.MenuAboutTranslation, rightLabel: locale.TranslationAuthor ?? "GSW2-community");

            builder.AddLabel(locale.MenuAboutGithub, GITHUB_URL);
            builder.AddLabel(locale.MenuAboutDiscord, DISCORD_URL);
            builder.AddLabel(locale.MenuAboutSupport, SUPPORT_URLS);
        }
    }
}