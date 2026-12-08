// ReSharper disable InconsistentNaming

namespace GunshotWound2.Configs {
    using System.Globalization;
    using System.Xml.Linq;
    using HealthFeature;
    using PainFeature;
    using Utils;

    public sealed class PlayerConfig : MainConfig.IConfig {
        public bool UseVanillaHealthSystem;
        public bool PoliceCanForgetYou;
        public bool PedsWillIgnoreUnconsciousPlayer;
        public bool CanDropWeapon;
        public HeadshotBehaviour HeadshotBehaviour;
        public bool RealisticSpineDamage;

        public int MoneyForHelmet;

        public float PainShockThreshold;
        public float PainRecoverySpeed;
        public float StressAnalgesia;
        public float BleedHealingSpeed;
        public float PainSlowMo;
        public bool UseScreenEffects;
        public SelfHealingSettings SelfHealing;
        public float RampagePainMult;
        public float AimShakingMult;

        public string sectionName => "Player.xml";

        public void FillFrom(XDocument doc) {
            XElement root = doc.Element(nameof(PlayerConfig))!;

            UseVanillaHealthSystem = root.Element(nameof(UseVanillaHealthSystem)).GetBool();
            PainShockThreshold = root.Element(nameof(PainShockThreshold)).GetFloat();
            PainRecoverySpeed = root.Element(nameof(PainRecoverySpeed)).GetFloat();
            StressAnalgesia = root.Element(nameof(StressAnalgesia)).GetFloat(defaultValue: Pain.DEFAULT_STRESS_ANALGESIA);
            BleedHealingSpeed = root.Element("BleedHealSpeed").GetFloat() / 1000f;
            PoliceCanForgetYou = root.Element("PoliceCanForget").GetBool();
            PedsWillIgnoreUnconsciousPlayer = root.Element(nameof(PedsWillIgnoreUnconsciousPlayer)).GetBool();
            CanDropWeapon = root.Element(nameof(CanDropWeapon)).GetBool();
            HeadshotBehaviour = root.Element(nameof(HeadshotBehaviour)).GetEnum(defaultValue: HeadshotBehaviour.Realistic);
            RealisticSpineDamage = root.Element(nameof(RealisticSpineDamage)).GetBool();
            PainSlowMo = root.Element(nameof(PainSlowMo)).GetFloat();
            UseScreenEffects = root.Element(nameof(UseScreenEffects)).GetBool();
            AimShakingMult = root.Element(nameof(AimShakingMult)).GetFloat();
            MoneyForHelmet = root.Element("HelmetCost").GetInt();
            RampagePainMult = root.Element(nameof(RampagePainMult)).GetFloat();
            SelfHealing = SelfHealingSettings.FromXElement(root);
        }

        public void Validate(MainConfig mainConfig, ILogger logger) {
            if (StressAnalgesia < 0f || StressAnalgesia > Pain.MAX_STRESS_ANALGESIA) {
                string max = Pain.MAX_STRESS_ANALGESIA.ToString(CultureInfo.InvariantCulture);
                logger.WriteError($"{nameof(StressAnalgesia)} must be between 0 and {max}");
            }

            SelfHealing.Validate(sectionName, logger);
        }

        public override string ToString() {
            return $"{nameof(PlayerConfig)}:\n"
                   + $"{nameof(MoneyForHelmet)}: {MoneyForHelmet.ToString()}\n"
                   + $"{nameof(PainShockThreshold)}: {PainShockThreshold.ToString(CultureInfo.InvariantCulture)}\n"
                   + $"{nameof(PainRecoverySpeed)}: {PainRecoverySpeed.ToString(CultureInfo.InvariantCulture)}\n"
                   + $"{nameof(StressAnalgesia)}: {StressAnalgesia.ToString(CultureInfo.InvariantCulture)}\n"
                   + $"{nameof(BleedHealingSpeed)}: {BleedHealingSpeed.ToString(CultureInfo.InvariantCulture)}\n"
                   + $"{SelfHealing.ToString()}\n"
                   + $"{nameof(PainSlowMo)}: {PainSlowMo.ToString(CultureInfo.InvariantCulture)}";
        }
    }
}