namespace GunshotWound2.Menu.Pages {
    using System;
    using System.Collections.Generic;
    using Configs;
    using LemonUI.Menus;

    public sealed class LanguagePage : MenuPage {
        private readonly List<(NativeItem item, string language)> languageItems = [];

        public LanguagePage(SharedData sharedData) : base(sharedData,
                                                          sharedData.localeConfig.MenuLanguage,
                                                          sharedData.localeConfig.MenuLanguageDescription) {
            foreach (string language in sharedData.localeConfig.Languages) {
                NativeItem item = AddButton(language, () => SelectLanguage(language));
                languageItems.Add((item, language));
            }
        }

        protected override void Refresh() {
            string current = sharedData.localeConfig.MenuLanguageCurrent;
            foreach ((NativeItem item, string language) in languageItems) {
                item.AltTitle = IsCurrent(language) ? current : string.Empty;
            }
        }

        private void SelectLanguage(string language) {
            if (IsCurrent(language)) {
                return;
            }

            (bool success, string reason) = sharedData.localeConfig.TryToLoad(sharedData.scriptPath, language);
            if (!success) {
                sharedData.logger.WriteError($"Can't load {language} localization: {reason}");
                return;
            }

            sharedData.mainConfig.Language = language;
            (success, reason) = MainConfig.TrySaveSelectedLanguage(sharedData.scriptPath, language);
            if (!success) {
                sharedData.logger.WriteError($"Can't save language {language}: {reason}");
            }
        }

        private bool IsCurrent(string language) {
            return string.Equals(language, sharedData.mainConfig.Language, StringComparison.OrdinalIgnoreCase);
        }
    }
}