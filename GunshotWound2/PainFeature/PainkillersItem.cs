namespace GunshotWound2.PainFeature {
    using InventoryFeature;

    public static class PainkillersItem {
        public const string KEY = "Painkillers";
        public static readonly ItemTemplate template = new(key: KEY,
                                                           pluralKey: "Inventory.Painkillers.Plural",
                                                           progressDescriptionKey: null,
                                                           applyDuration: 2f,
                                                           selfAnimation: ("mp_player_intdrink", "loop_bottle"),
                                                           otherAnimation: ("mp_common", "givetake1_b"),
                                                           otherRagdollAnimation: ("amb@medic@standing@tendtodead@idle_a", "idle_c"),
                                                           effect: new PainkillersItemEffect());
    }
}