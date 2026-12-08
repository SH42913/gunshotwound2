// ReSharper disable InconsistentNaming

namespace GunshotWound2.HealthFeature {
    using System.Globalization;
    using System.Xml.Linq;
    using Utils;

    public struct SelfHealingSettings {
        private const string NODE_NAME = "SelfHealing";
        private const float DEFAULT_LIMIT_WITH_TRAUMAS = 0.5f;

        public float Rate;
        public float LimitWithTraumas;

        private bool hasNode;
        private bool hasRate;

        public static SelfHealingSettings FromXElement(XElement root) {
            XElement node = root.Element(NODE_NAME);
            return new SelfHealingSettings {
                Rate = node.GetFloat(nameof(Rate)),
                LimitWithTraumas = node.GetFloat(nameof(LimitWithTraumas), defaultValue: DEFAULT_LIMIT_WITH_TRAUMAS),
                hasNode = node != null,
                hasRate = node?.Attribute(nameof(Rate)) != null,
            };
        }

        public void Validate(string configName, ILogger logger) {
            if (!hasNode) {
                logger.WriteWarning($"{configName}: {NODE_NAME} node not found, self-healing is disabled. Check your config");
                return;
            }

            if (!hasRate) {
                logger.WriteWarning($"{configName}: {NODE_NAME} has no {nameof(Rate)}, self-healing is disabled");
            }

            if (Rate < 0f) {
                logger.WriteWarning($"{configName}: {NODE_NAME} {nameof(Rate)} can't be negative, 0 will be used");
                Rate = 0f;
            }

            if (LimitWithTraumas < 0f || LimitWithTraumas > 1f) {
                string defaultLimit = DEFAULT_LIMIT_WITH_TRAUMAS.ToString(CultureInfo.InvariantCulture);
                logger.WriteWarning($"{configName}: {NODE_NAME} {nameof(LimitWithTraumas)} must be in range 0-1, "
                                    + $"default {defaultLimit} will be used");

                LimitWithTraumas = DEFAULT_LIMIT_WITH_TRAUMAS;
            }
        }

        public override string ToString() {
            return $"{NODE_NAME}: {nameof(Rate)} {Rate.ToString(CultureInfo.InvariantCulture)}, "
                   + $"{nameof(LimitWithTraumas)} {LimitWithTraumas.ToString(CultureInfo.InvariantCulture)}";
        }
    }
}