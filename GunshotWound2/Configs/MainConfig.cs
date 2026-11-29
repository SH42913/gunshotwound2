// ReSharper disable InconsistentNaming

namespace GunshotWound2.Configs {
    using System;
    using System.IO;
    using System.Xml.Linq;
    using GTA;
    using Utils;

    public sealed class MainConfig {
        public interface IConfig {
            public string sectionName { get; }
            public void FillFrom(XDocument doc);
            public void Validate(MainConfig mainConfig, ILogger logger);
        }

        private sealed class ValidationLogger : ILogger {
            private readonly ILogger logger;

            public string sectionName;
            public int errorCount;

            public ValidationLogger(ILogger logger) {
                this.logger = logger;
            }

            public void WriteInfo(string message) {
                logger.WriteInfo($"{sectionName}: {message}");
            }

            public void WriteWarning(string message) {
                logger.WriteWarning($"{sectionName}: {message}");
            }

            public void WriteError(string message) {
                errorCount++;
                logger.WriteError($"{sectionName}: {message}");
            }
        }

        public const string WEIGHT_ATTRIBUTE_NAME = "Weight";
        public const float DAMAGE_MODIFIER = 0.1f;
        public static readonly char[] Separator = [';',];

        public const string NOTIFICATIONS_SECTION_NAME = "Notifications.xml";
        private const string NOTIFICATIONS_ROOT_NAME = "Notifications";
        private const string LANGUAGE_NODE_NAME = "Language";
        public const string EN_LOCALE_NAME = "EN";

        public readonly WoundConfig woundConfig;
        public readonly PedsConfig pedsConfig;
        public readonly PlayerConfig playerConfig;
        public readonly WeaponConfig weaponConfig;
        public readonly ArmorConfig armorConfig;
        public readonly InventoryConfig inventoryConfig;
        public readonly BodyPartConfig bodyPartConfig;
        public readonly TraumaConfig traumaConfig;

        public InputListener.Scheme CheckSelfKey;
        public InputListener.Scheme CheckClosestKey;
        public InputListener.Scheme BandagesSelfKey;
        public InputListener.Scheme BandagesClosestKey;
        public InputListener.Scheme PainkillersSelfKey;
        public InputListener.Scheme PainkillersClosestKey;
        public InputListener.Scheme DeathKey;
        public InputListener.Scheme HealKey;
        public InputListener.Scheme HelmetKey;
        public InputListener.Scheme PauseKey;
        public InputListener.Scheme MenuKey;
        public InputListener.GamepadScheme MenuGamepad;

        public string Language = EN_LOCALE_NAME;
        public bool InfoMessages = true;
        public bool PedsMessages = true;
        public bool WoundsMessages = true;
        public bool CriticalMessages = true;

        public bool HelpTipsEnabled;
        public float HelpTipDuration;
        public float HelpTipMinInterval;
        public float HelpTipMaxInterval;

        public bool HitNotificationEnabled;
        public bool CantDetectWeaponNotificationEnabled;

        public int HelpTipDurationInMs => (int)(HelpTipDuration * 1000);

        private readonly IConfig[] configs;

        public MainConfig() {
            playerConfig = new PlayerConfig();
            woundConfig = new WoundConfig();
            pedsConfig = new PedsConfig();
            weaponConfig = new WeaponConfig();
            armorConfig = new ArmorConfig();
            inventoryConfig = new InventoryConfig();
            bodyPartConfig = new BodyPartConfig();
            traumaConfig = new TraumaConfig();

            // order is loading order
            configs = new IConfig[] {
                playerConfig,
                pedsConfig,
                inventoryConfig,
                woundConfig,
                traumaConfig,
                bodyPartConfig,
                armorConfig,
                weaponConfig,
            };
        }

        public void ApplyTo(Notifier notifier) {
            notifier.info.show = InfoMessages;
            notifier.peds.show = PedsMessages;
            notifier.wounds.show = WoundsMessages;
            notifier.critical.show = CriticalMessages;
        }

        public override string ToString() {
            return $"{woundConfig}\n" + $"{pedsConfig}\n" + $"{playerConfig}";
        }

        public (bool success, string reason, string trace) TryToLoad(string scriptPath, ILogger logger) {
            string section = null;
            try {
                foreach (IConfig config in configs) {
                    section = config.sectionName;
                    config.FillFrom(LoadDocument(scriptPath, section));
                }

                section = nameof(FillHotkeysFrom);
                XDocument doc = LoadDocument(scriptPath, "KeyBinds.xml");
                FillHotkeysFrom(doc);

                section = nameof(FillNotifications);
                doc = LoadDocument(scriptPath, NOTIFICATIONS_SECTION_NAME);
                FillNotifications(doc);
                UpdateLanguageFromGame(scriptPath, doc, logger);
            } catch (Exception e) {
                return (false, $"Failed loading of {section}:\n{e.Message}", e.StackTrace);
            }

            return (true, null, null);
        }

        private void UpdateLanguageFromGame(string scriptPath, XDocument doc, ILogger logger) {
            XElement root = doc.Element(NOTIFICATIONS_ROOT_NAME);
            if (root == null) {
                return;
            }

            bool useGameLanguage = root.Element("TakeLanguageFromGame").GetBool();
            if (!useGameLanguage) {
                return;
            }

            XElement languageNode = root.Element(LANGUAGE_NODE_NAME);
            if (languageNode == null) {
                return;
            }

            string gameLanguage = GetGameLanguage();
            if (gameLanguage != null) {
                Language = gameLanguage;
            }

            string nodeValue = languageNode.GetString();
            if (Language == nodeValue) {
                return;
            }

            (bool success, string reason) = TrySaveSetting(scriptPath, NOTIFICATIONS_SECTION_NAME, LANGUAGE_NODE_NAME, Language);
            if (!success) {
                logger.WriteWarning($"Can't save game language {Language} to {NOTIFICATIONS_SECTION_NAME}: {reason}");
            }
        }

        public static (bool success, string reason) TrySaveSetting(string scriptPath,
                                                                   string sectionName,
                                                                   string elementName,
                                                                   bool value,
                                                                   string attributeName = "Value") {
            return TrySaveSetting(scriptPath, sectionName, elementName, value ? "TRUE" : "FALSE", attributeName);
        }

        public static (bool success, string reason) TrySaveSelectedLanguage(string scriptPath, string language) {
            (bool success, string reason) = TrySaveSetting(scriptPath, NOTIFICATIONS_SECTION_NAME, LANGUAGE_NODE_NAME, language);
            if (!success) {
                return (false, reason);
            }

            bool isGameLanguage = string.Equals(language, GetGameLanguage(), StringComparison.OrdinalIgnoreCase);
            return TrySaveSetting(scriptPath, NOTIFICATIONS_SECTION_NAME, "TakeLanguageFromGame", isGameLanguage);
        }

        private static string GetGameLanguage() {
            return Game.Language switch {
                GTA.Language.American          => "EN",
                GTA.Language.French            => "FR",
                GTA.Language.German            => "DE",
                GTA.Language.Spanish           => "SPA",
                GTA.Language.Portuguese        => "PT-BR",
                GTA.Language.Polish            => "PL",
                GTA.Language.Russian           => "RU",
                GTA.Language.Korean            => "KR",
                GTA.Language.Japanese          => "JP",
                GTA.Language.Chinese           => "ZH-HK",
                GTA.Language.ChineseSimplified => "ZH-CN",
                _                              => null,
            };
        }

        private static (bool success, string reason) TrySaveSetting(string scriptPath,
                                                                    string sectionName,
                                                                    string elementName,
                                                                    string value,
                                                                    string attributeName = "Value") {
            try {
                string path = GetPathForSection(scriptPath, sectionName);
                if (!File.Exists(path)) {
                    return (false, $"GSW Config was not found at {path}");
                }

                XDocument doc = XDocument.Load(path, LoadOptions.PreserveWhitespace);
                XElement element = doc.Root?.Element(elementName);
                if (element == null) {
                    return (false, $"Element {elementName} was not found in {sectionName}");
                }

                element.SetAttributeValue(attributeName, value);
                doc.Save(path, SaveOptions.DisableFormatting);
            } catch (Exception e) {
                return (false, e.Message);
            }

            return (true, null);
        }

        public bool ValidateConfigs(ILogger logger) {
            var validationLogger = new ValidationLogger(logger);
            foreach (IConfig config in configs) {
                validationLogger.sectionName = config.sectionName;
                config.Validate(this, validationLogger);
            }

            return validationLogger.errorCount < 1;
        }

        private static XDocument LoadDocument(string scriptPath, string sectionName) {
            string path = GetPathForSection(scriptPath, sectionName);
            if (!File.Exists(path)) {
                throw new Exception($"GSW Config was not found at {path}");
            }

            return XDocument.Load(path);
        }

        private void FillHotkeysFrom(XDocument doc) {
            XElement root = doc.Element("KeyBinds")!;
            CheckSelfKey = root.Element(nameof(CheckSelfKey)).GetKeyScheme();
            CheckClosestKey = root.Element(nameof(CheckClosestKey)).GetKeyScheme();
            BandagesSelfKey = root.Element(nameof(BandagesSelfKey)).GetKeyScheme();
            BandagesClosestKey = root.Element(nameof(BandagesClosestKey)).GetKeyScheme();
            PainkillersSelfKey = root.Element(nameof(PainkillersSelfKey)).GetKeyScheme();
            PainkillersClosestKey = root.Element(nameof(PainkillersClosestKey)).GetKeyScheme();
            DeathKey = root.Element(nameof(DeathKey)).GetKeyScheme();
            HealKey = root.Element(nameof(HealKey)).GetKeyScheme();
            HelmetKey = root.Element("GetHelmetKey").GetKeyScheme();
            PauseKey = root.Element(nameof(PauseKey)).GetKeyScheme();
            MenuKey = root.Element(nameof(MenuKey)).GetKeyScheme();
            MenuGamepad = root.Element(nameof(MenuGamepad)).GetGamepadScheme();
        }

        private void FillNotifications(XDocument doc) {
            XElement node = doc.Element(NOTIFICATIONS_ROOT_NAME);
            if (node == null) {
                return;
            }

            Language = node.Element(LANGUAGE_NODE_NAME).GetString();
            InfoMessages = node.Element("Info").GetBool();
            PedsMessages = node.Element("OtherPeds").GetBool();
            WoundsMessages = node.Element("Wounds").GetBool();
            CriticalMessages = node.Element("Critical").GetBool();

            XElement helpNode = node.Element("HelpTips");
            HelpTipsEnabled = helpNode.GetBool("Enabled");
            HelpTipDuration = helpNode.GetFloat("TipDurationInSec");
            HelpTipMinInterval = helpNode.GetFloat("MinIntervalInSec");
            HelpTipMaxInterval = helpNode.GetFloat("MaxIntervalInSec");

            HitNotificationEnabled = node.Element("HitNotification").GetBool("Enabled");
            CantDetectWeaponNotificationEnabled = node.Element("CantDetectWeaponNotification").GetBool("Enabled");
        }

        private static string GetPathForSection(string scriptPath, string sectionName) {
            string scriptFolder = Path.GetDirectoryName(scriptPath);

            // ReSharper disable once AssignNullToNotNullAttribute
            return Path.Combine(scriptFolder, "Configs", sectionName);
        }
    }
}