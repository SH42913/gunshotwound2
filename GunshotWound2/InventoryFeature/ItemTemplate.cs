namespace GunshotWound2.InventoryFeature {
    using Configs;

    public sealed class ItemTemplate {
        public readonly string key;
        public readonly string pluralKey;
        public readonly string progressDescriptionKey;
        public readonly float applyDuration;
        public readonly (string dict, string name) selfAnimation;
        public readonly (string dict, string name) otherAnimation;
        public readonly (string dict, string name) otherRagdollAnimation;
        public readonly IItemEffect effect;

        public ItemTemplate(string key,
                            string pluralKey,
                            string progressDescriptionKey,
                            float applyDuration,
                            (string, string) selfAnimation,
                            (string, string) otherAnimation,
                            (string, string) otherRagdollAnimation,
                            IItemEffect effect) {
            this.key = key;
            this.pluralKey = pluralKey;
            this.progressDescriptionKey = progressDescriptionKey;
            this.applyDuration = applyDuration;
            this.selfAnimation = selfAnimation;
            this.otherAnimation = otherAnimation;
            this.otherRagdollAnimation = otherRagdollAnimation;
            this.effect = effect;
        }

        public string GetPluralTranslation(LocaleConfig localeConfig, int count) {
            string translation = localeConfig.GetTranslation(pluralKey);
            return string.Format(translation, count.ToString());
        }

        public override string ToString() {
            return key;
        }
    }
}