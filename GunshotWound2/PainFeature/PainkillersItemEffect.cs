namespace GunshotWound2.PainFeature {
    using System.Xml.Linq;
    using InventoryFeature;
    using Scellecs.Morpeh;
    using Utils;

    public sealed class PainkillersItemEffect : IItemEffect {
        public const string TYPE = "Painkillers";
        private const float DEFAULT_RATE = 0.5f;
        private const float DEFAULT_DURATION = 90f;
        private const float DEFAULT_PAIN_MULT = 0.5f;

        private readonly float painRecoveryRate;
        private readonly float duration;
        private readonly float incomingPainMult;

        private PainkillersItemEffect(float painRecoveryRate, float duration, float incomingPainMult) {
            this.painRecoveryRate = painRecoveryRate;
            this.duration = duration;
            this.incomingPainMult = incomingPainMult;
        }

        public static IItemEffect FromXml(XElement node) {
            return new PainkillersItemEffect(painRecoveryRate: node.GetFloat("Rate", defaultValue: DEFAULT_RATE),
                                             duration: node.GetFloat("Duration", defaultValue: DEFAULT_DURATION),
                                             incomingPainMult: node.GetFloat("PainMult", defaultValue: DEFAULT_PAIN_MULT));
        }

        public void Validate(string itemName, ILogger logger) {
            if (painRecoveryRate < 0f) {
                logger.WriteError($"Item {itemName}: {TYPE} effect must have Rate not less than 0");
            }

            if (duration <= 0f) {
                logger.WriteError($"Item {itemName}: {TYPE} effect must have Duration greater than 0");
            }

            if (incomingPainMult < 0f || incomingPainMult > 1f) {
                logger.WriteError($"Item {itemName}: {TYPE} effect must have PainMult between 0 and 1");
            }
        }

        public bool CanUse(in ItemUseContext context, out string message) {
            message = null;
            return true;
        }

        public string OnStart(in ItemUseContext context) {
            return context.sharedData.localeConfig.YouTryToUsePainkillers;
        }

        public void ApplyEffect(in ItemUseContext context, out string successMessage) {
            context.target.SetComponent(new PainkillersEffect {
                painRecoveryRate = painRecoveryRate,
                remainingTime = duration,
                incomingPainMult = incomingPainMult,
            });

            successMessage = context.sharedData.localeConfig.PainkillersSuccess;
        }
    }
}