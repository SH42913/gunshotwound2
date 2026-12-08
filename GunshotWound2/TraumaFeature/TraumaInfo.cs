namespace GunshotWound2.TraumaFeature {
    using Configs;
    using Scellecs.Morpeh;

    public struct TraumaInfo : IComponent {
        public EcsEntity target;
        public BodyPartConfig.BodyPart bodyPart;
        public string name;
        public string reason;
        public int time;
    }
}