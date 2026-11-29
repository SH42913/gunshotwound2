// ReSharper disable InconsistentNaming

namespace GunshotWound2.Configs {
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Linq;
    using GTA;
    using SHVDN;
    using Utils;

    public sealed class WeaponConfig : MainConfig.IConfig {
        private const string WEAPON_PREFIX = "WEAPON_";
        private const string GADGET_PREFIX = "GADGET_";
        private const string VEHICLE_WEAPON_PREFIX = "VEHICLE_WEAPON_";

        public readonly struct Weapon {
            public readonly string Key;
            public readonly string ShortDesc;
            public readonly DBPContainer DBPMults;
            public readonly HashSet<uint> Hashes;
            public readonly (string key, int weight)[] Wounds;
            public readonly float ChanceToCauseTrauma;
            public readonly float HelmetSafeChance;
            public readonly string SafeArmorLevel;
            public readonly int ArmorDamage;
            public readonly int Pellets;
            public readonly string TakedownWound;
            public readonly string TangentialWound;
            public readonly bool UseRandomBone;

            public bool IsValid => !string.IsNullOrEmpty(Key);

            public Weapon(string key,
                          string shortDesc,
                          DBPContainer dbpMults,
                          HashSet<uint> hashes,
                          (string key, int weight)[] wounds,
                          float chanceToCauseTrauma,
                          float helmetSafeChance,
                          string safeArmorLevel,
                          int armorDamage,
                          int pellets,
                          string takedownWound,
                          string tangentialWound,
                          bool useRandomBone) {
                Key = key;
                ShortDesc = shortDesc;
                DBPMults = dbpMults;
                Hashes = hashes;
                Wounds = wounds;
                ChanceToCauseTrauma = chanceToCauseTrauma;
                HelmetSafeChance = helmetSafeChance;
                SafeArmorLevel = safeArmorLevel;
                ArmorDamage = armorDamage;
                Pellets = pellets;
                TakedownWound = takedownWound;
                TangentialWound = tangentialWound;
                UseRandomBone = useRandomBone;
            }
        }

        public uint WEAPON_FALL;
        public uint WEAPON_BLEEDING;
        public uint WEAPON_EXHAUSTION;
        public uint WEAPON_FIRE;
        public uint WEAPON_RAMMED_BY_CAR;
        public uint WEAPON_RUN_OVER_BY_CAR;

        public int MaxDamageDelay;
        public bool UseSpecialStunDamage;
        public bool CleanLastDamageFromPed;
        public bool FallbackToFallDamage;
        public float StunPainPercent;
        public HashSet<uint> IgnoreSet;
        public Weapon[] Weapons;

        public float LightFallThreshold;
        public float HardFallThreshold;

        public float LightRunOverThreshold;
        public float HardRunOverThreshold;
        public float HardRunOverVehMassReference;
        public float CarCrashReferenceSpeed;
        public float HardFallHitsExponent;
        public float HardRunOverHitsExponent;
        public float CarCrashHitsExponent;

        public Weapon Stun;
        public Weapon LightFall;
        public Weapon HardFall;
        public Weapon LightRunOverCar;
        public Weapon HardRunOverCar;
        public Weapon CarCrash;

        public string sectionName => "Weapons.xml";

        private readonly List<string> invalidWeapons = new();

        public void FillFrom(XDocument doc) {
            XElement root = doc.Element(nameof(WeaponConfig))!;
            MaxDamageDelay = root.Element(nameof(MaxDamageDelay)).GetInt();

            XElement specialStunDamage = root.Element("SpecialStunDamage");
            UseSpecialStunDamage = specialStunDamage.GetBool("Enabled");
            StunPainPercent = specialStunDamage.GetFloat(nameof(StunPainPercent));
            CleanLastDamageFromPed = root.Element(nameof(CleanLastDamageFromPed)).GetBool();
            FallbackToFallDamage = root.Element(nameof(FallbackToFallDamage)).GetBool();
            IgnoreSet = ExtractWeaponHashes(root.Element(nameof(IgnoreSet)));

            XElement weaponsNode = root.Element(nameof(Weapons))!;
            Weapons = weaponsNode.Elements().Select(GetStatsForWeapon).ToArray();

            Stun = FindWeapon(nameof(Stun));
            LightFall = FindWeapon(nameof(LightFall));
            HardFall = FindWeapon(nameof(HardFall));
            LightRunOverCar = FindWeapon(nameof(LightRunOverCar));
            HardRunOverCar = FindWeapon(nameof(HardRunOverCar));
            CarCrash = FindWeapon(nameof(CarCrash));

            const string minSpeedName = "MinSpeed";
            LightFallThreshold = weaponsNode.Element(nameof(LightFall)).GetFloat(minSpeedName);
            HardFallThreshold = weaponsNode.Element(nameof(HardFall)).GetFloat(minSpeedName);
            LightRunOverThreshold = weaponsNode.Element(nameof(LightRunOverCar)).GetFloat(minSpeedName);
            HardRunOverThreshold = weaponsNode.Element(nameof(HardRunOverCar)).GetFloat(minSpeedName);
            HardRunOverVehMassReference = weaponsNode.Element(nameof(HardRunOverCar)).GetFloat("VehMassReference");
            CarCrashReferenceSpeed = weaponsNode.Element(nameof(CarCrash)).GetFloat("ReferenceSpeed");

            const string hitsExponentName = "HitsExponent";
            HardFallHitsExponent = weaponsNode.Element(nameof(HardFall)).GetFloat(hitsExponentName, defaultValue: 1f);
            HardRunOverHitsExponent = weaponsNode.Element(nameof(HardRunOverCar)).GetFloat(hitsExponentName, defaultValue: 1f);
            CarCrashHitsExponent = weaponsNode.Element(nameof(CarCrash)).GetFloat(hitsExponentName, defaultValue: 1f);

            WEAPON_FALL = GetWeaponHash(nameof(WEAPON_FALL));
            WEAPON_BLEEDING = GetWeaponHash(nameof(WEAPON_BLEEDING));
            WEAPON_EXHAUSTION = GetWeaponHash(nameof(WEAPON_EXHAUSTION));
            WEAPON_FIRE = GetWeaponHash(nameof(WEAPON_FIRE));
            WEAPON_RAMMED_BY_CAR = GetWeaponHash(nameof(WEAPON_RAMMED_BY_CAR));
            WEAPON_RUN_OVER_BY_CAR = GetWeaponHash(nameof(WEAPON_RUN_OVER_BY_CAR));
        }

        public void Validate(MainConfig mainConfig, ILogger logger) {
            foreach (string invalidWeapon in invalidWeapons) {
                logger.WriteWarning($"{invalidWeapon} is not valid weapon. GSW2 will ignore it.");
            }

            ValidateSpecialWeapon(Stun, nameof(Stun), logger);
            ValidateSpecialWeapon(LightFall, nameof(LightFall), logger);
            ValidateSpecialWeapon(HardFall, nameof(HardFall), logger);
            ValidateSpecialWeapon(LightRunOverCar, nameof(LightRunOverCar), logger);
            ValidateSpecialWeapon(HardRunOverCar, nameof(HardRunOverCar), logger);
            ValidateSpecialWeapon(CarCrash, nameof(CarCrash), logger);

            HardFallHitsExponent = ValidateHitsExponent(HardFallHitsExponent, nameof(HardFall), logger);
            HardRunOverHitsExponent = ValidateHitsExponent(HardRunOverHitsExponent, nameof(HardRunOverCar), logger);
            CarCrashHitsExponent = ValidateHitsExponent(CarCrashHitsExponent, nameof(CarCrash), logger);

            Dictionary<string, WoundConfig.Wound> wounds = mainConfig.woundConfig.Wounds;
            foreach (Weapon weapon in Weapons) {
                foreach ((string key, int _) in weapon.Wounds) {
                    if (!wounds.ContainsKey(key)) {
                        logger.WriteError($"{weapon.Key} has invalid wound {key}");
                    }
                }

                if (weapon.Key != nameof(Stun) && !RandomExtensions.IsValidForWeightedRandom(weapon.Wounds)) {
                    logger.WriteError($"{weapon.Key} must have at least one wound with positive weight and no negative weights");
                }

                if (!string.IsNullOrEmpty(weapon.TakedownWound) && !wounds.ContainsKey(weapon.TakedownWound)) {
                    logger.WriteError($"{weapon.Key} has invalid TakedownWound {weapon.TakedownWound}");
                }

                if (!string.IsNullOrEmpty(weapon.TangentialWound) && !wounds.ContainsKey(weapon.TangentialWound)) {
                    logger.WriteError($"{weapon.Key} has invalid TangentialWound {weapon.TangentialWound}");
                }

                bool isValidArmor = string.IsNullOrEmpty(weapon.SafeArmorLevel)
                                    || Array.Exists(mainConfig.armorConfig.Levels, x => x.Key == weapon.SafeArmorLevel);

                if (!isValidArmor) {
                    logger.WriteError($"{weapon.Key} has invalid armor level {weapon.SafeArmorLevel}");
                }
            }

            SuggestWeapons(logger);
        }

        private Weapon FindWeapon(string key) {
            foreach (Weapon weapon in Weapons) {
                if (weapon.Key == key) {
                    return weapon;
                }
            }

            return default;
        }

        private static float ValidateHitsExponent(float exponent, string key, ILogger logger) {
            if (exponent > 0f) {
                return exponent;
            }

            logger.WriteWarning($"{key} HitsExponent must be positive, 1 will be used");
            return 1f;
        }

        private static void ValidateSpecialWeapon(in Weapon weapon, string key, ILogger logger) {
            if (!weapon.IsValid) {
                logger.WriteError($"Special weapon {key} is missing in {nameof(Weapons)}");
            }
        }

        private void SuggestWeapons(ILogger logger) {
            HashSet<uint>[] allHashSets = Weapons
                                          .Select(x => x.Hashes)
                                          .Append(IgnoreSet)
                                          .ToArray();

            foreach (uint hash in NativeMemory.GetAllWeaponHashesForHumanPeds()) {
                var alreadyRegistered = false;
                foreach (HashSet<uint> set in allHashSets) {
                    if (set.Contains(hash)) {
                        alreadyRegistered = true;
                        break;
                    }
                }

                if (!alreadyRegistered) {
                    logger.WriteInfo($"Weapon {BuildWeaponName(hash)} can be added to GSW2");
                }
            }
        }

        private Weapon GetStatsForWeapon(XElement weaponNode) {
            string key = weaponNode.Name.LocalName;
            HashSet<uint> hashes = ExtractWeaponHashes(weaponNode);
            (string, int)[] wounds = ExtractWounds(weaponNode);

            string shortDesc = weaponNode.GetString(nameof(Weapon.ShortDesc));
            var dbp = new DBPContainer(weaponNode, isMult: true);
            float traumaChance = weaponNode.GetFloat(nameof(Weapon.ChanceToCauseTrauma), defaultValue: 0f);
            float helmetChance = weaponNode.GetFloat(nameof(Weapon.HelmetSafeChance), defaultValue: 0f);
            string safeArmorLevel = weaponNode.GetString(nameof(Weapon.SafeArmorLevel));
            int armorDamage = weaponNode.GetInt(nameof(Weapon.ArmorDamage), defaultValue: 0);
            int pellets = weaponNode.GetInt(nameof(Weapon.Pellets), defaultValue: 1);
            string takedownWound = weaponNode.Element(nameof(Weapon.TakedownWound)).GetString(nameof(WoundConfig.Wound.Key));
            string tangentialWound = weaponNode.Element(nameof(Weapon.TangentialWound)).GetString(nameof(WoundConfig.Wound.Key));
            bool useRandomBone = weaponNode.GetBool(nameof(Weapon.UseRandomBone));
            return new Weapon(key,
                              shortDesc,
                              dbp,
                              hashes,
                              wounds,
                              traumaChance,
                              helmetChance,
                              safeArmorLevel,
                              armorDamage,
                              pellets,
                              takedownWound,
                              tangentialWound,
                              useRandomBone);
        }

        private static (string, int)[] ExtractWounds(XElement weaponNode) {
            XElement woundsNode = weaponNode.Element(nameof(Weapon.Wounds))!;
            return woundsNode.Elements(nameof(WoundConfig.Wound))
                             .Select(x => (x.GetString(nameof(WoundConfig.Wound.Key)), x.GetInt(MainConfig.WEIGHT_ATTRIBUTE_NAME)))
                             .ToArray();
        }

        private HashSet<uint> ExtractWeaponHashes(XElement node) {
            var set = new HashSet<uint>();
            foreach (XElement element in node.Elements()) {
                const string attributeName = "Hashes";
                string attributeValue = element.GetString(attributeName);
                if (string.IsNullOrEmpty(attributeValue)) {
                    continue;
                }

                string[] splitStrings = attributeValue.Split(MainConfig.Separator, StringSplitOptions.RemoveEmptyEntries);
                foreach (string weaponString in splitStrings) {
                    uint hash = GetWeaponHash(weaponString);
                    if (GTAHelpers.IsValidWeapon(hash)) {
                        set.Add(hash);
                    } else {
                        invalidWeapons.Add(weaponString);
                    }
                }
            }

            return set;
        }

        private static uint GetWeaponHash(string weaponString, string fallbackPrefix = WEAPON_PREFIX) {
            if (uint.TryParse(weaponString, out uint hash)) {
                return hash;
            }

            weaponString = weaponString.ToUpperInvariant();
            string name = weaponString.StartsWith(WEAPON_PREFIX, StringComparison.Ordinal)
                          || weaponString.StartsWith(GADGET_PREFIX, StringComparison.Ordinal)
                          || weaponString.StartsWith(VEHICLE_WEAPON_PREFIX, StringComparison.Ordinal)
                    ? weaponString
                    : fallbackPrefix + weaponString;

            return StringHash.AtStringHashUtf8(name);
        }

        public static string BuildWeaponName(uint hash) {
            string name = GTA.Weapon.GetHumanNameFromHash((WeaponHash)hash);
            return $"{name}({hash.ToString()})";
        }
    }
}