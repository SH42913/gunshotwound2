// ReSharper disable InconsistentNaming

namespace GunshotWound2.Configs {
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Linq;
    using InventoryFeature;
    using Utils;

    public sealed class InventoryConfig : MainConfig.IConfig {
        public readonly struct Loadout {
            public readonly (string Key, int Count)[] items;

            public Loadout((string, int)[] items) {
                this.items = items;
            }
        }

        public bool BlipsToMedkits;
        public float TimeToRefreshMedkits;
        public string MedkitModel;
        public bool DontSpendMedicalItemsInEmergencyVehicles;

        public ItemTemplate[] Items;

        public Loadout DefaultLoadout;
        public Loadout MedkitLoadout;
        public Loadout EmergencyVehicleLoadout;

        public string sectionName => "Inventory.xml";

        public void FillFrom(XDocument doc) {
            XElement root = doc.Element(nameof(InventoryConfig))!;
            Items = root.Element(nameof(Items))?.Elements("Item").Select(ItemTemplate.FromXml).ToArray() ?? [];
            DefaultLoadout = GetLoadout(root, nameof(DefaultLoadout));
            MedkitLoadout = GetLoadout(root, nameof(MedkitLoadout));
            EmergencyVehicleLoadout = GetLoadout(root, nameof(EmergencyVehicleLoadout));
            DontSpendMedicalItemsInEmergencyVehicles = root.Element(nameof(DontSpendMedicalItemsInEmergencyVehicles)).GetBool();

            XElement medkitNode = root.Element(nameof(BlipsToMedkits));
            BlipsToMedkits = medkitNode.GetBool();
            TimeToRefreshMedkits = medkitNode.GetFloat("RefreshTime");
            MedkitModel = medkitNode.GetString("ModelName");
        }

        public void Validate(MainConfig mainConfig, ILogger logger) {
            if (Items.Length < 1) {
                logger.WriteError($"There are no items in {nameof(Items)}");
            }

            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (ItemTemplate item in Items) {
                item.Validate(logger);
                if (!string.IsNullOrEmpty(item.key) && !keys.Add(item.key)) {
                    logger.WriteError($"Item {item.key} is defined more than once");
                }
            }

            ValidateLoadout(DefaultLoadout, nameof(DefaultLoadout), keys, logger);
            ValidateLoadout(MedkitLoadout, nameof(MedkitLoadout), keys, logger);
            ValidateLoadout(EmergencyVehicleLoadout, nameof(EmergencyVehicleLoadout), keys, logger);
        }

        private static void ValidateLoadout(in Loadout loadout, string loadoutName, HashSet<string> keys, ILogger logger) {
            foreach ((string key, int count) in loadout.items) {
                if (key == null || !keys.Contains(key)) {
                    logger.WriteError($"{loadoutName} contains unknown item {key}");
                }

                if (count < 1) {
                    logger.WriteError($"{loadoutName} must have Count greater than 0 for item {key}");
                }
            }
        }

        private static Loadout GetLoadout(XElement root, string loadoutName) {
            XElement node = root.Element(loadoutName)!;

            (string key, int count)[] items = node.Elements("Item")
                                                  .Select(x => {
                                                      string key = x.GetString("Key");
                                                      int count = x.GetInt("Count");
                                                      return (key, count);
                                                  })
                                                  .ToArray();

            return new Loadout(items);
        }
    }
}