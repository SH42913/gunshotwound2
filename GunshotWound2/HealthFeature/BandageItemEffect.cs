namespace GunshotWound2.HealthFeature {
    using GTA;
    using InventoryFeature;
    using PedsFeature;
    using Scellecs.Morpeh;

    public sealed class BandageItemEffect : IItemEffect {
        private readonly float severityMult;

        public BandageItemEffect(float severityMult) {
            this.severityMult = severityMult;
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