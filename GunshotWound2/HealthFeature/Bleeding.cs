namespace GunshotWound2.HealthFeature {
    using Configs;
    using Scellecs.Morpeh;

    public struct Bleeding : IComponent {
        public EcsEntity target;
        public BodyPartConfig.BodyPart bodyPart;
        public string name;
        public string reason;
        public float severity;
        public bool isInternal;
        public bool bluntDamageReason;

        public bool isProcessed;
        public int processedTime;
    }

    public static class BleedingExtensions {
        public static EcsEntity CreateCommonBleeding(this EcsEntity target,
                                                     in BodyPartConfig.BodyPart bodyPart,
                                                     float severity,
                                                     string name,
                                                     string reason,
                                                     bool bluntDamageReason,
                                                     EcsEntity entity = null) {
            entity ??= target.world.CreateEntity();
            entity.SetComponent(new Bleeding {
                target = target,
                bodyPart = bodyPart,
                name = name,
                reason = reason,
                severity = severity,
                bluntDamageReason = bluntDamageReason,
            });

            return entity;
        }

        public static void CreateInternalBleeding(this EcsEntity target,
                                                  in BodyPartConfig.BodyPart bodyPart,
                                                  float severity,
                                                  string name,
                                                  string reason,
                                                  EcsEntity traumaEntity = null) {
            traumaEntity ??= target.world.CreateEntity();
            traumaEntity.SetComponent(new Bleeding {
                target = target,
                bodyPart = bodyPart,
                name = name,
                reason = reason,
                severity = severity,
                isInternal = true,
            });
        }
    }
}