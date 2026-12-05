namespace GunshotWound2.HealthFeature {
    using System.Xml.Linq;
    using GTA;
    using InventoryFeature;
    using PedsFeature;
    using Scellecs.Morpeh;
    using Utils;

    public sealed class BandageItemEffect : IItemEffect {
        public const string TYPE = "Bandages";
        private const float DEFAULT_SEVERITY_MULT = 0.5f;

        private readonly float severityMult;

        private BandageItemEffect(float severityMult) {
            this.severityMult = severityMult;
        }

        public static IItemEffect FromXml(XElement node) {
            return new BandageItemEffect(severityMult: node.GetFloat("SeverityMult", defaultValue: DEFAULT_SEVERITY_MULT));
        }

        public void Validate(string itemName, ILogger logger) {
            if (severityMult < 0f || severityMult > 1f) {
                logger.WriteError($"Item {itemName}: {TYPE} effect must have SeverityMult between 0 and 1");
            }
        }

        public bool CanUse(in ItemUseContext context, out string message) {
            ref Health health = ref context.target.GetComponent<Health>(out bool hasHealth);
            if (!hasHealth || health.bleedingToBandage.IsNullOrDisposed()) {
#if DEBUG
                string targetName = context.target.GetComponent<ConvertedPed>().name;
                context.sharedData.logger.WriteInfo($"There's no bleeding to bandage at {targetName}");
#endif
                message = context.isInProgress ? context.sharedData.localeConfig.BandageFailed : null;
                return false;
            }

            if (health.isDead) {
                message = context.sharedData.localeConfig.BandageFailed;
                return false;
            }

            message = null;
            return true;
        }

        public string OnStart(in ItemUseContext context) {
            ref ConvertedPed convertedTarget = ref context.target.GetComponent<ConvertedPed>();
            convertedTarget.thisPed.PlayAmbientSpeech("GENERIC_CURSE_HIGH", SpeechModifier.ForceShouted);

            EcsEntity bleedingToBandage = context.target.GetComponent<Health>().bleedingToBandage;
            string bleedingName = bleedingToBandage.GetComponent<Bleeding>().name;
            return string.Format(context.sharedData.localeConfig.YouTryToBandage, bleedingName);
        }

        public void ApplyEffect(in ItemUseContext context, out string successMessage) {
            ref Health health = ref context.target.GetComponent<Health>();
            ref Bleeding bleeding = ref health.bleedingToBandage.GetComponent<Bleeding>();
            bleeding.severity *= severityMult;

            health.bleedingToBandage = null;
            successMessage = string.Format(context.sharedData.localeConfig.BandageSuccess, bleeding.name);
        }
    }
}