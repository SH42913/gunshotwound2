namespace GunshotWound2.PainFeature {
    using System;
    using Scellecs.Morpeh;
    using Utils;

    [Serializable]
    public struct Pain : IComponent {
        public const float DEFAULT_STRESS_ANALGESIA = 0.55f;
        public const float MAX_STRESS_ANALGESIA = 0.9f;

        public float amount;
        public float diff;
        public float recoveryRate;
        public float max;

        public float analgesia;
        public float stressAnalgesia;
        public float stressAnalgesiaMax;

        public Notifier.Color statusColor;
    }

    public static class PainExtensions {
        public static bool HasPain(this in Pain pain) {
            return pain.amount > 0f;
        }

        public static float PerceivedMult(this in Pain pain) {
            return 1f - pain.analgesia;
        }

        public static float PerceivedPercent(this in Pain pain) {
            return pain.amount * pain.PerceivedMult() / pain.max;
        }

        public static float MaskedPercent(this in Pain pain) {
            return pain.amount * pain.analgesia / pain.max;
        }

        public static void AddInjuryPain(this ref Pain pain, float value) {
            pain.diff += value;

            if (!pain.TooMuchPain()) {
                pain.stressAnalgesia = pain.stressAnalgesiaMax;
            }
        }

        public static void EnsurePainOverflow(this ref Pain pain) {
            const float ensurePainOverflow = 0.05f;
            float percent = pain.PerceivedPercent();
            if (percent - 1f < ensurePainOverflow) {
                pain.diff += ensurePainOverflow * pain.max;
            }
        }

        public static void Reset(this ref Pain pain) {
            pain.amount = 0f;
            pain.diff = 0f;
            pain.analgesia = 0f;
            pain.stressAnalgesia = 0f;
        }

        public static bool TooMuchPain(this in Pain pain) {
            return pain.PerceivedPercent() >= 1f;
        }

        public static float TimeToRecover(this in Pain pain) {
            if (!pain.TooMuchPain()) {
                return 0f;
            }

            float perceivedMax = pain.max / pain.PerceivedMult();
            return (pain.amount - perceivedMax) / pain.recoveryRate;
        }
    }
}