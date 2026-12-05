namespace GunshotWound2.InventoryFeature {
    using System.Xml.Linq;
    using Utils;

    public readonly struct ItemAnimation {
        public readonly string dict;
        public readonly string name;

        public bool IsValid => !string.IsNullOrEmpty(dict) && !string.IsNullOrEmpty(name);

        private ItemAnimation(string dict, string name) {
            this.dict = dict;
            this.name = name;
        }

        public static ItemAnimation FromXml(XElement node) {
            return new ItemAnimation(node.GetString("Dict"), node.GetString("Name"));
        }

        public override string ToString() {
            return $"{dict}/{name}";
        }
    }
}