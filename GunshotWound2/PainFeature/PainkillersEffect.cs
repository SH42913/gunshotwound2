namespace GunshotWound2.PainFeature {
    using System;
    using Scellecs.Morpeh;

    [Serializable]
    public struct PainkillersEffect : IComponent {
        public float painReduction;
        public float fadeTime;
        public float remainingTime;
        public float painRecoveryRate;
        public bool effectIsActive;
    }
}