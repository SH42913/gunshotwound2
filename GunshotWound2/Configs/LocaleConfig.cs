// ReSharper disable InconsistentNaming
// ReSharper disable UnassignedField.Global due fields are filling with reflection 

namespace GunshotWound2.Configs {
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using Leopotam.Localization;

    public sealed class LocaleConfig {
        private const string DEFAULT_TRANSLATION_AUTHOR = "GSW2-community";

        private Localization localization;

        public IReadOnlyList<string> Languages { get; private set; }

        public string HelmetProtectedYou;
        public string ArmorProtectedYou;
        public string ArmorPenetrated;

        public string YourHealth;
        public string HisHealth;
        public string HerHealth;
        public string Pain;
        public string PainDecreasedMessage;
        public string TotallyHealedMessage;

        public string Wounds;
        public string WoundLeadsToTrauma;

        public string DontHaveMoneyForHelmet;

        public string InternalBleeding;
        public string TraumaType;

        public string PlayerNervesCritMessage;
        public string ManNervesCritMessage;
        public string WomanNervesCritMessage;

        public string PlayerHeartCritMessage;
        public string ManHeartCritMessage;
        public string WomanHeartCritMessage;

        public string PlayerLungsCritMessage;
        public string ManLungsCritMessage;
        public string WomanLungsCritMessage;

        public string PlayerStomachCritMessage;
        public string ManStomachCritMessage;
        public string WomanStomachCritMessage;

        public string PlayerArmsCritMessage;
        public string ManArmsCritMessage;
        public string WomanArmsCritMessage;

        public string PlayerLegsCritMessage;
        public string ManLegsCritMessage;
        public string WomanLegsCritMessage;

        public string UnbearablePainMessage;

        public string ThanksForUsing;
        public string GswStopped;
        public string GswIsPaused;
        public string GswIsWorking;
        public string GswPauseTip;
        public string GswCantDetectWeapon;

        public string YouTryToBandage;
        public string YouTryToUsePainkillers;
        public string BandageFailed;
        public string BandageSuccess;
        public string NoBleedingToBandage;

        public string ArmorDestroyed;
        public string DeathReason;
        public string BleedingReason;
        public string GiveUpDeathReason;
        public string RunningWithScissors;
        public string HitNotificationWithWeapon;
        public string HitNotificationDefault;
        public string HitNotificationTrauma;

        public string FoundItems;
        public string YourInventory;
        public string HandsAreBusy;
        public string AnyItemProgress;
        public string StayStillWhileUsingItem;
        public string PainkillersSuccess;
        public string PainkillersRemainingTime;
        public string PainkillersQTE;

        public string CheckHelpMessage;
        public string BandageHelpMessage;
        public string PainkillerHelpMessage;
        public string MedkitsHelpMessage;
        public string ClosestPedHelpMessage;
        public string MedkitsOnMapHelpMessage;
        public string TraumaHelpMessage;
        public string DeathKeyHelpMessage;

        public string YourStatus;
        public string HisStatus;
        public string HerStatus;

        public string MenuMainTitle;
        public string MenuModStatus;
        public string MenuModStatusDescription;
        public string MenuModWorking;
        public string MenuModPaused;
        public string MenuExamine;
        public string MenuExamineDescription;
        public string MenuExamineSelf;
        public string MenuExamineClosest;
        public string MenuNoClosestPed;
        public string MenuInventory;
        public string MenuInventoryDescription;
        public string MenuItemUseSelf;
        public string MenuItemUseClosest;
        public string MenuItemCantUse;
        public string MenuHelmet;
        public string MenuHelmetDescription;
        public string MenuHelmetRemoveDescription;
        public string MenuGiveUp;
        public string MenuGiveUpDescription;
        public string MenuGiveUpConfirm;
        public string MenuSettings;
        public string MenuSettingsDescription;
        public string MenuLanguage;
        public string MenuLanguageDescription;
        public string MenuLanguageCurrent;
        public string MenuSettingsInfo;
        public string MenuSettingsInfoDescription;
        public string MenuSettingsOtherPeds;
        public string MenuSettingsOtherPedsDescription;
        public string MenuSettingsWounds;
        public string MenuSettingsWoundsDescription;
        public string MenuSettingsCritical;
        public string MenuSettingsCriticalDescription;
        public string MenuSettingsHelpTips;
        public string MenuSettingsHelpTipsDescription;
        public string MenuSettingsHitNotification;
        public string MenuSettingsHitNotificationDescription;
        public string MenuSettingsCantDetectWeapon;
        public string MenuSettingsCantDetectWeaponDescription;
        public string MenuSettingsScreenEffects;
        public string MenuSettingsScreenEffectsDescription;
        public string MenuCheats;
        public string MenuCheatsDescription;
        public string MenuAbout;
        public string MenuAboutDescription;
        public string MenuAboutVersion;
        public string MenuAboutAuthor;
        public string MenuAboutTranslation;
        public string MenuAboutGithub;
        public string MenuAboutDiscord;
        public string MenuAboutSupport;
        public string MenuUnavailableOnPause;

        public string TranslationAuthor;

        public (bool success, string reason) TryToLoad(string scriptPath, string language) {
            string path = Path.ChangeExtension(scriptPath, ".csv");
            if (!File.Exists(path)) {
                return (false, "Localization file was not found");
            }

            var doc = new FileInfo(path);
            try {
                LoadLocalization(language, doc.OpenRead());
            } catch (Exception e) {
                return (false, e.Message);
            }

            return (true, null);
        }

        private void LoadLocalization(string language, Stream stream) {
            GswStopped = "Something went wrong with GSW2 :(";

            localization = new Localization(defaultLanguage: MainConfig.EN_LOCALE_NAME);
            localization.SetDefaultAsFallback(true);
            localization.SetLanguage(language);

            using var reader = new StreamReader(stream);
            bool success = localization.AddSource(reader.ReadToEnd(), category: "Base");
            if (!success) {
                throw new Exception("Can't parse localization file");
            }

            Languages = localization.GetLanguages(category: "Base");

            Type stringType = typeof(string);
            FieldInfo[] fields = typeof(LocaleConfig).GetFields(BindingFlags.Instance | BindingFlags.Public);
            foreach (FieldInfo field in fields) {
                if (field.FieldType == stringType) {
                    string translation = GetTranslation(field.Name);
                    field.SetValue(this, translation);
                }
            }

            if (string.IsNullOrEmpty(TranslationAuthor)) {
                TranslationAuthor = DEFAULT_TRANSLATION_AUTHOR;
            }
        }

        public string GetTranslation(string key) {
            return localization.Get(key, "Base").Item1;
        }
    }
}