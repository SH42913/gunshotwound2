namespace GunshotWound2.HealthFeature {
    using InventoryFeature;

    public static class BandageItem {
        public const string KEY = "Bandages";
        public static readonly ItemTemplate template = new(key: KEY,
                                                           pluralKey: "Inventory.Bandages.Plural",
                                                           progressDescriptionKey: "BandagingProgress",
                                                           applyDuration: 5f,
                                                           selfAnimation: ("move_m@_idles@shake_off", "shakeoff_1"),
                                                           otherAnimation: (
                                                               "anim@amb@clubhouse@tutorial@bkr_tut_ig3@",
                                                               "machinic_loop_mechandplayer"),
                                                           otherRagdollAnimation: (
                                                               "anim@amb@clubhouse@tutorial@bkr_tut_ig3@",
                                                               "machinic_loop_mechandplayer"),
                                                           effect: new BandageItemEffect(severityMult: 0.5f));

        public static bool IsBandage(this ItemTemplate item) {
            return item?.effect is BandageItemEffect;
        }
    }
}