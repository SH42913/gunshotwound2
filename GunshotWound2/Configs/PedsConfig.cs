// ReSharper disable InconsistentNaming

namespace GunshotWound2.Configs {
    using System;
    using System.Globalization;
    using System.Xml.Linq;
    using Utils;

    [Flags]
    public enum GswTargets {
        ALL = 0,
        COMPANION = 1 << 0,
        DISLIKE = 1 << 1,
        HATE = 1 << 2,
        LIKE = 1 << 3,
        NEUTRAL = 1 << 4,
        PEDESTRIAN = 1 << 5,
        RESPECT = 1 << 6,
    }

    public sealed class PedsConfig : MainConfig.IConfig {
        public GswTargets Targets;
        public bool UseVanillaHealthSystem;
        public HeadshotBehaviour HeadshotBehaviour;
        public bool ShowFullHealthInfo;
        public bool DontActivateRagdollFromBulletImpact;
        public bool RealisticSpineDamage;
        public float ClosestPedRange;

        public int MinAccuracy;
        public int MaxAccuracy;

        public int MinShootRate;
        public int MaxShootRate;

        public int MinStartHealth;
        public int MaxStartHealth;
        public float MaximalBleedStopSpeed;
        public float SelfHealingRate;

        public float MinPainShockThreshold;
        public float MaxPainShockThreshold;
        public float MaximalPainRecoverSpeed;
        public float MinDelayedPainPercent;
        public float MaxDelayedPainPercent;

        public StatusMoveSets MaleStatusMoveSets;
        public StatusMoveSets FemaleStatusMoveSets;

        public string sectionName => "Peds.xml";
        public bool CustomAccuracyEnabled => MinAccuracy > 0 && MaxAccuracy > 0;
        public bool CustomShootRateEnabled => MinShootRate > 0 && MaxShootRate > 0;

        public void FillFrom(XDocument doc) {
            XElement root = doc.Element(nameof(PedsConfig))!;

            UseVanillaHealthSystem = root.Element(nameof(UseVanillaHealthSystem)).GetBool();
            HeadshotBehaviour = root.Element(nameof(HeadshotBehaviour)).GetEnum(defaultValue: HeadshotBehaviour.SecondHitDeath);
            ShowFullHealthInfo = root.Element(nameof(ShowFullHealthInfo)).GetBool();
            DontActivateRagdollFromBulletImpact = root.Element(nameof(DontActivateRagdollFromBulletImpact)).GetBool();
            RealisticSpineDamage = root.Element(nameof(RealisticSpineDamage)).GetBool();
            ClosestPedRange = root.Element(nameof(ClosestPedRange)).GetFloat();

            XElement healthNode = root.Element("CustomHealth");
            MinStartHealth = healthNode.GetInt("Min");
            MaxStartHealth = healthNode.GetInt("Max");

            XElement painNode = root.Element("PainShockThreshold");
            MinPainShockThreshold = painNode.GetFloat("Min");
            MaxPainShockThreshold = painNode.GetFloat("Max");

            XElement delayedPainNode = root.Element("DelayedPainPercent");
            MinDelayedPainPercent = delayedPainNode.GetFloat("Min", defaultValue: PlayerConfig.DEFAULT_DELAYED_PAIN_PERCENT);
            MaxDelayedPainPercent = delayedPainNode.GetFloat("Max", defaultValue: PlayerConfig.DEFAULT_DELAYED_PAIN_PERCENT);

            XElement accuracyNode = root.Element("CustomAccuracy");
            MinAccuracy = accuracyNode.GetInt("Min");
            MaxAccuracy = accuracyNode.GetInt("Max");

            XElement rateNode = root.Element("CustomShootRate");
            MinShootRate = rateNode.GetInt("Min");
            MaxShootRate = rateNode.GetInt("Max");

            MaximalPainRecoverSpeed = root.Element("PainRecoverySpeed").GetFloat();
            MaximalBleedStopSpeed = root.Element("BleedHealSpeed").GetFloat() / 1000f;
            SelfHealingRate = root.Element(nameof(SelfHealingRate)).GetFloat();

            MaleStatusMoveSets = StatusMoveSets.FromXElement(root, nameof(MaleStatusMoveSets));
            FemaleStatusMoveSets = StatusMoveSets.FromXElement(root, nameof(FemaleStatusMoveSets));

            XElement targetsNode = root.Element("Targets");
            GswTargets targets = 0;
            if (targetsNode.GetBool("COMPANION")) {
                targets |= GswTargets.COMPANION;
            }

            if (targetsNode.GetBool("DISLIKE")) {
                targets |= GswTargets.DISLIKE;
            }

            if (targetsNode.GetBool("HATE")) {
                targets |= GswTargets.HATE;
            }

            if (targetsNode.GetBool("LIKE")) {
                targets |= GswTargets.LIKE;
            }

            if (targetsNode.GetBool("NEUTRAL")) {
                targets |= GswTargets.NEUTRAL;
            }

            if (targetsNode.GetBool("PEDESTRIAN")) {
                targets |= GswTargets.PEDESTRIAN;
            }

            if (targetsNode.GetBool("RESPECT")) {
                targets |= GswTargets.RESPECT;
            }

            Targets = targets;
        }

        public void Validate(MainConfig mainConfig, ILogger logger) {
            if (MinDelayedPainPercent > MaxDelayedPainPercent) {
                logger.WriteError("DelayedPainPercent has Min greater than Max");
            }
        }

        public override string ToString() {
            return $"{nameof(PedsConfig)}:\n"
                   + $"BleedStop: {MaximalBleedStopSpeed.ToString(CultureInfo.InvariantCulture)}\n"
                   + $"StartHealth: {MinStartHealth.ToString()} - {MaxStartHealth.ToString()}\n"
                   + $"MaximalPain: {MinPainShockThreshold.ToString(CultureInfo.InvariantCulture)}-{MaxPainShockThreshold.ToString(CultureInfo.InvariantCulture)}\n"
                   + $"DelayedPain: {MinDelayedPainPercent.ToString(CultureInfo.InvariantCulture)}-{MaxDelayedPainPercent.ToString(CultureInfo.InvariantCulture)}\n"
                   + $"Accuracy: {MinAccuracy.ToString()} - {MaxAccuracy.ToString()}\n"
                   + $"ShootRate: {MinShootRate.ToString()} - {MaxShootRate.ToString()}\n"
                   + $"PainRecoverSpeed: {MaximalPainRecoverSpeed.ToString(CultureInfo.InvariantCulture)}";
        }
    }
}