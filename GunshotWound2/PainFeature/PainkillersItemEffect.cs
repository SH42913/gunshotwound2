namespace GunshotWound2.PainFeature {
    using System;
    using System.Xml.Linq;
    using InventoryFeature;
    using Scellecs.Morpeh;
    using Utils;

    public sealed class PainkillersItemEffect : IItemEffect {
        public const string TYPE = "Painkillers";
        private const float MAX_PAIN_REDUCTION = 0.9f;
        private const float DEFAULT_PAIN_REDUCTION = 0.5f;
        private const float DEFAULT_DURATION = 90f;
        private const float DEFAULT_FADE_TIME = 10f;
        private const float DEFAULT_RATE = 0f;

        private readonly float painReduction;
        private readonly float duration;
        private readonly float fadeTime;
        private readonly float painRecoveryRate;

        private PainkillersItemEffect(float painReduction, float duration, float fadeTime, float painRecoveryRate) {
            this.painReduction = painReduction;
            this.duration = duration;
            this.fadeTime = fadeTime;
            this.painRecoveryRate = painRecoveryRate;
        }

        public static IItemEffect FromXml(XElement node) {
            return new PainkillersItemEffect(painReduction: node.GetFloat("PainReduction", defaultValue: DEFAULT_PAIN_REDUCTION),
                                             duration: node.GetFloat("Duration", defaultValue: DEFAULT_DURATION),
                                             fadeTime: node.GetFloat("FadeTime", defaultValue: DEFAULT_FADE_TIME),
                                             painRecoveryRate: node.GetFloat("Rate", defaultValue: DEFAULT_RATE));
        }

        public void Validate(string itemName, ILogger logger) {
            if (painReduction < 0f || painReduction > MAX_PAIN_REDUCTION) {
                logger.WriteError($"Item {itemName}: {TYPE} effect must have PainReduction between 0 and {MAX_PAIN_REDUCTION}");
            }

            if (duration <= 0f) {
                logger.WriteError($"Item {itemName}: {TYPE} effect must have Duration greater than 0");
            }

            if (fadeTime < 0f || fadeTime > duration) {
                logger.WriteError($"Item {itemName}: {TYPE} effect must have FadeTime between 0 and Duration");
            }

            if (painRecoveryRate < 0f) {
                logger.WriteError($"Item {itemName}: {TYPE} effect must have Rate not less than 0");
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
                painReduction = painReduction,
                fadeTime = fadeTime,
                remainingTime = duration,
                painRecoveryRate = painRecoveryRate,
            });

            ref Pain pain = ref context.target.GetComponent<Pain>(out bool hasPain);
            if (hasPain) {
                pain.amount = Math.Min(pain.amount, pain.max);
            }

            successMessage = context.sharedData.localeConfig.PainkillersSuccess;
        }
    }
}