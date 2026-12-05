namespace GunshotWound2.InventoryFeature {
    using System;
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Configs;
    using HealthFeature;
    using PainFeature;
    using Utils;

    public sealed class ItemTemplate {
        private static readonly Dictionary<string, Func<XElement, IItemEffect>> EFFECT_FACTORIES = new() {
            { BandageItemEffect.TYPE, BandageItemEffect.FromXml },
            { PainkillersItemEffect.TYPE, PainkillersItemEffect.FromXml },
        };

        public readonly string key;
        public readonly string pluralKey;
        public readonly string progressKey;
        public readonly float useDuration;
        public readonly ItemAnimation selfAnimation;
        public readonly ItemAnimation otherAnimation;
        public readonly ItemAnimation otherRagdollAnimation;
        public readonly IItemEffect effect;

        private readonly string effectType;

        private ItemTemplate(string key,
                             string pluralKey,
                             string progressKey,
                             float useDuration,
                             ItemAnimation selfAnimation,
                             ItemAnimation otherAnimation,
                             ItemAnimation otherRagdollAnimation,
                             string effectType,
                             IItemEffect effect) {
            this.key = key;
            this.pluralKey = pluralKey;
            this.progressKey = progressKey;
            this.useDuration = useDuration;
            this.selfAnimation = selfAnimation;
            this.otherAnimation = otherAnimation;
            this.otherRagdollAnimation = otherRagdollAnimation;
            this.effectType = effectType;
            this.effect = effect;
        }

        public static ItemTemplate FromXml(XElement node) {
            XElement effectNode = node.Element("Effect");
            string effectType = effectNode.GetString("Type");
            IItemEffect effect =
                    effectType != null && EFFECT_FACTORIES.TryGetValue(effectType, out Func<XElement, IItemEffect> factory)
                            ? factory(effectNode)
                            : null;

            return new ItemTemplate(key: node.GetString("Key"),
                                    pluralKey: node.GetString("PluralKey"),
                                    progressKey: node.GetString("ProgressKey"),
                                    useDuration: node.GetFloat("UseDuration"),
                                    selfAnimation: ItemAnimation.FromXml(node.Element("SelfAnimation")),
                                    otherAnimation: ItemAnimation.FromXml(node.Element("OtherAnimation")),
                                    otherRagdollAnimation: ItemAnimation.FromXml(node.Element("OtherRagdollAnimation")),
                                    effectType: effectType,
                                    effect: effect);
        }

        public void Validate(ILogger logger) {
            string itemName = string.IsNullOrEmpty(key) ? "without Key" : key;
            if (string.IsNullOrEmpty(key)) {
                logger.WriteError("Item must have Key");
            }

            if (string.IsNullOrEmpty(pluralKey)) {
                logger.WriteError($"Item {itemName} must have PluralKey");
            }

            if (useDuration <= 0f) {
                logger.WriteError($"Item {itemName} must have UseDuration greater than 0");
            }

            ValidateAnimation(selfAnimation, "SelfAnimation", itemName, logger);
            ValidateAnimation(otherAnimation, "OtherAnimation", itemName, logger);
            ValidateAnimation(otherRagdollAnimation, "OtherRagdollAnimation", itemName, logger);

            if (effect != null) {
                effect.Validate(itemName, logger);
            } else {
                string knownTypes = string.Join(", ", EFFECT_FACTORIES.Keys);
                logger.WriteError(string.IsNullOrEmpty(effectType)
                                          ? $"Item {itemName} must have <Effect Type=\"...\"/>, known types: {knownTypes}"
                                          : $"Item {itemName} has unknown effect type {effectType}, known types: {knownTypes}");
            }
        }

        public string GetPluralTranslation(LocaleConfig localeConfig, int count) {
            string translation = localeConfig.GetTranslation(pluralKey);
            return string.Format(translation, count.ToString());
        }

        public override string ToString() {
            return key;
        }

        private static void ValidateAnimation(in ItemAnimation animation, string animationName, string itemName, ILogger logger) {
            if (!animation.IsValid) {
                logger.WriteError($"Item {itemName} must have {animationName} with Dict and Name");
            }
        }
    }
}