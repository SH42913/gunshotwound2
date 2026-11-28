namespace GunshotWound2.Menu.Pages {
    using Configs;

    public sealed class SettingsPage : MenuPage {
        public SettingsPage(SharedData sharedData) : base(sharedData,
                                                          sharedData.localeConfig.MenuSettings,
                                                          sharedData.localeConfig.MenuSettingsDescription) {
            LocaleConfig locale = sharedData.localeConfig;
            MainConfig mainConfig = sharedData.mainConfig;

            AddPage(new LanguagePage(sharedData));

            AddCheckbox(locale.MenuSettingsInfo,
                        () => mainConfig.InfoMessages,
                        value => {
                            mainConfig.InfoMessages = value;
                            ApplyNotifierFilters();
                            Save(MainConfig.NOTIFICATIONS_SECTION_NAME, elementName: "Info", value);
                        },
                        locale.MenuSettingsInfoDescription);

            AddCheckbox(locale.MenuSettingsOtherPeds,
                        () => mainConfig.PedsMessages,
                        value => {
                            mainConfig.PedsMessages = value;
                            ApplyNotifierFilters();
                            Save(MainConfig.NOTIFICATIONS_SECTION_NAME, elementName: "OtherPeds", value);
                        },
                        locale.MenuSettingsOtherPedsDescription);

            AddCheckbox(locale.MenuSettingsWounds,
                        () => mainConfig.WoundsMessages,
                        value => {
                            mainConfig.WoundsMessages = value;
                            ApplyNotifierFilters();
                            Save(MainConfig.NOTIFICATIONS_SECTION_NAME, elementName: "Wounds", value);
                        },
                        locale.MenuSettingsWoundsDescription);

            AddCheckbox(locale.MenuSettingsCritical,
                        () => mainConfig.CriticalMessages,
                        value => {
                            mainConfig.CriticalMessages = value;
                            ApplyNotifierFilters();
                            Save(MainConfig.NOTIFICATIONS_SECTION_NAME, elementName: "Critical", value);
                        },
                        locale.MenuSettingsCriticalDescription);

            AddCheckbox(locale.MenuSettingsHelpTips,
                        () => mainConfig.HelpTipsEnabled,
                        value => {
                            mainConfig.HelpTipsEnabled = value;
                            Save(MainConfig.NOTIFICATIONS_SECTION_NAME, elementName: "HelpTips", value, attributeName: "Enabled");
                        },
                        locale.MenuSettingsHelpTipsDescription);

            AddCheckbox(locale.MenuSettingsHitNotification,
                        () => mainConfig.HitNotificationEnabled,
                        value => {
                            mainConfig.HitNotificationEnabled = value;
                            Save(MainConfig.NOTIFICATIONS_SECTION_NAME,
                                 elementName: "HitNotification",
                                 value,
                                 attributeName: "Enabled");
                        },
                        locale.MenuSettingsHitNotificationDescription);

            AddCheckbox(locale.MenuSettingsCantDetectWeapon,
                        () => mainConfig.CantDetectWeaponNotificationEnabled,
                        value => {
                            mainConfig.CantDetectWeaponNotificationEnabled = value;
                            Save(MainConfig.NOTIFICATIONS_SECTION_NAME,
                                 elementName: "CantDetectWeaponNotification",
                                 value,
                                 attributeName: "Enabled");
                        },
                        locale.MenuSettingsCantDetectWeaponDescription);

            PlayerConfig playerConfig = mainConfig.playerConfig;
            AddCheckbox(locale.MenuSettingsScreenEffects,
                        () => playerConfig.UseScreenEffects,
                        value => {
                            playerConfig.UseScreenEffects = value;
                            sharedData.cameraService.useScreenEffects = value;
                            Save(playerConfig.sectionName, nameof(PlayerConfig.UseScreenEffects), value);
                        },
                        locale.MenuSettingsScreenEffectsDescription);
        }

        private void ApplyNotifierFilters() {
            sharedData.mainConfig.ApplyTo(sharedData.notifier);
        }

        private void Save(string sectionName, string elementName, bool value, string attributeName = "Value") {
            (bool success, string reason) =
                    MainConfig.TrySaveSetting(sharedData.scriptPath, sectionName, elementName, value, attributeName);

            if (!success) {
                sharedData.logger.WriteError($"Can't save {elementName} to {sectionName}: {reason}");
            }
        }
    }
}