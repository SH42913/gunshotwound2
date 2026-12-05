namespace GunshotWound2.PainFeature {
    using System;
    using Scellecs.Morpeh;

    [Serializable]
    public struct PainkillersEffect : IComponent {
        public float painRecoveryRate;
        public float remainingTime;
        public float incomingPainMult;
        public bool effectIsActive;
        public bool initialClampDone;
    }
}