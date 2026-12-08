namespace GunshotWound2.Services {
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Configs;
    using HealthFeature;
    using InventoryFeature;
    using PainFeature;
    using PedsFeature;
    using Scellecs.Morpeh;
    using TraumaFeature;
    using Utils;

    public sealed class PedStateService {
        private readonly struct BleedDesc {
            public readonly string name;
            public readonly string reason;
            public readonly Notifier.Color color;
            public readonly string bodyPartLocKey;
            public readonly bool toBeBandaged;

            private readonly int time;
            private readonly bool isTrauma;

            public BleedDesc(in Bleeding bleeding, bool toBeBandaged, Notifier.Color color) {
                name = bleeding.name;
                reason = bleeding.reason;
                bodyPartLocKey = bleeding.bodyPart.LocKey;
                time = bleeding.processedTime;
                isTrauma = false;

                this.toBeBandaged = toBeBandaged;
                this.color = color;
            }

            public BleedDesc(in TraumaInfo traumaInfo, bool toBeBandaged, Notifier.Color color) {
                name = traumaInfo.name;
                reason = traumaInfo.reason;
                bodyPartLocKey = traumaInfo.bodyPart.LocKey;
                time = traumaInfo.time;
                isTrauma = true;

                this.toBeBandaged = toBeBandaged;
                this.color = color;
            }

            public static int Compare(BleedDesc x, BleedDesc y) {
                int traumaCompare = y.isTrauma.CompareTo(x.isTrauma);
                return traumaCompare == 0
                        ? x.time.CompareTo(y.time)
                        : traumaCompare;
            }
        }

        private static readonly Comparison<BleedDesc> BLEED_DESC_COMPARISON = BleedDesc.Compare;

        private readonly Notifier notifier;
        private readonly MainConfig mainConfig;
        private readonly LocaleConfig localeConfig;

        private readonly StringBuilder stringBuilder = new();
        private readonly List<BleedDesc> bleedBuffer = new();
        private int lastPost;

        public PedStateService(Notifier notifier, MainConfig mainConfig, LocaleConfig localeConfig) {
            this.notifier = notifier;
            this.mainConfig = mainConfig;
            this.localeConfig = localeConfig;
        }

        public void Check(EcsEntity pedEntity) {
            notifier.HideAllLast();

            string message = BuildString(pedEntity);
            lastPost = notifier.ReplaceOne(message, blinking: true, lastPost);
        }

        public string BuildString(EcsEntity pedEntity) {
            ref ConvertedPed convertedPed = ref pedEntity.GetComponent<ConvertedPed>();
            ref Health health = ref pedEntity.GetComponent<Health>();
            ref Inventory inventory = ref pedEntity.GetComponent<Inventory>(out bool hasInventory);
            ref CurrentlyUsingItem currentlyUsing = ref pedEntity.GetComponent<CurrentlyUsingItem>(out _);

            stringBuilder.Clear();
            stringBuilder.Append("<C></C>");
            ShowStatus(pedEntity, ref convertedPed, ref health);

#if DEBUG
            const bool showFullHealthInfo = true;
#else
            bool showFullHealthInfo = convertedPed.isPlayer || mainConfig.pedsConfig.ShowFullHealthInfo;
#endif

            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (showFullHealthInfo) {
                ShowHealth(ref convertedPed, ref health);
                ShowPain(pedEntity, health);
                ShowPainkillersEffect(pedEntity, health);
            }

            ShowArmor(ref convertedPed, ref health);
            ShowBleedingWounds(pedEntity, ref convertedPed, ref health, ref currentlyUsing);
            if (hasInventory) {
                ShowInventory(ref inventory, ref currentlyUsing, health);
            }

            return stringBuilder.ToString();
        }

        private void ShowHealth(ref ConvertedPed convertedPed, ref Health health) {
            string healthType = convertedPed.isPlayer
                    ? localeConfig.YourHealth
                    : convertedPed.isMale
                            ? localeConfig.HisHealth
                            : localeConfig.HerHealth;

            stringBuilder.AppendEndOfLine();
            stringBuilder.SetDefaultColor();
            if (health.isDead) {
                stringBuilder.Append(localeConfig.DeathReason);
                stringBuilder.Append(": ");
                Notifier.Color.RED.AppendTo(stringBuilder);

                string reason = health.lastDamageReason;
                if (!string.IsNullOrEmpty(health.lastDamageReason)) {
                    stringBuilder.Append(reason);
                } else if (TryGetMostDangerousBleeding(health, out string name)) {
                    stringBuilder.AppendFormat("{0} ({1})", localeConfig.BleedingReason, name);
                } else {
                    stringBuilder.AppendFormat("UNKNOWN");
                }
            } else {
                int currentHealth = WoundConfig.ConvertHealthFromNative(convertedPed.thisPed.Health);
                int maxHealth = WoundConfig.ConvertHealthFromNative(health.max);
                float healthPercent = (float)currentHealth / maxHealth;

                stringBuilder.Append(healthType);
                stringBuilder.Append(": ");
                ShowGauge(healthPercent, health.statusColor);

#if DEBUG
                stringBuilder.SetDefaultColor();
                stringBuilder.AppendFormat(" ({0})", healthPercent.ToString("P0"));
#endif
            }

            stringBuilder.SetDefaultColor();
        }

        private static bool TryGetMostDangerousBleeding(in Health health, out string name) {
            name = null;
            if (health.mostDangerousBleeding.IsNullOrDisposed()) {
                return false;
            }

            ref Bleeding bleeding = ref health.mostDangerousBleeding.GetComponent<Bleeding>(out bool hasBleeding);
            if (!hasBleeding) {
                return false;
            }

            name = bleeding.name;
            return true;
        }

        private void ShowStatus(EcsEntity entity, ref ConvertedPed convertedPed, ref Health health) {
            string statusType = convertedPed.isPlayer
                    ? localeConfig.YourStatus
                    : convertedPed.isMale
                            ? localeConfig.HisStatus
                            : localeConfig.HerStatus;

            stringBuilder.Append(statusType);
            stringBuilder.Append(": ");

            ref Traumas traumas = ref entity.GetComponent<Traumas>(out bool hasTraumas);

            string statusKey;
            Notifier.Color statusColor;
            if (health.isDead) {
                statusKey = "Status.Dead";
                statusColor = Notifier.Color.RED;
            } else if (hasTraumas && traumas.HasActive(Traumas.Effects.Head)) {
                statusKey = "Status.Unconscious";
                statusColor = Notifier.Color.RED;
            } else if (hasTraumas && traumas.HasActive(Traumas.Effects.Spine)) {
                statusKey = "Status.Immobilized";
                statusColor = Notifier.Color.ORANGE;
            } else if (convertedPed.status != null) {
                statusKey = convertedPed.status.LocKey;
                statusColor = convertedPed.status.Color;
            } else {
                statusKey = "Status.Stable";
                statusColor = Notifier.Color.GREEN;
            }

            string status = localeConfig.GetTranslation(statusKey);
            statusColor.AppendTo(stringBuilder);
            stringBuilder.Append(status);
        }

        private void ShowArmor(ref ConvertedPed convertedPed, ref Health health) {
            if (health.isDead) {
                return;
            }

            int armor = convertedPed.thisPed.Armor;
            if (!mainConfig.armorConfig.TryGetArmorLevel(armor, out ArmorConfig.Level armorLevel)) {
                return;
            }

            stringBuilder.AppendEndOfLine();
            stringBuilder.SetDefaultColor();

            string label = localeConfig.GetTranslation("Armor.Label");
            stringBuilder.AppendFormat(label, armorLevel.ShortDesc);
#if DEBUG
            stringBuilder.AppendFormat(" ({0})", armor.ToString());
#endif
            stringBuilder.AppendEndOfLine();

            float saveProbability = mainConfig.armorConfig.GetArmorSaveProbability(armorLevel, armor);
            Notifier.Color saveChanceColor = saveProbability switch {
                >= 1f   => Notifier.Color.GREEN,
                >= 0.6f => Notifier.Color.YELLOW,
                >= 0.3f => Notifier.Color.ORANGE,
                _       => Notifier.Color.RED,
            };

            saveChanceColor.AppendTo(stringBuilder);

            string message = localeConfig.GetTranslation("Armor.SaveChance");
            stringBuilder.AppendFormat(message, armorLevel.TestRound, saveProbability.ToString("P0"));
            stringBuilder.SetDefaultColor();
        }

        private void ShowPain(EcsEntity pedEntity, in Health health) {
            ref Pain pain = ref pedEntity.GetComponent<Pain>();
            if (!pain.HasPain() || health.isDead) {
                return;
            }

            stringBuilder.AppendEndOfLine();
            stringBuilder.Append(localeConfig.Pain);
            stringBuilder.Append(": ");

            float painPercent = pain.PerceivedPercent();
            ShowGauge(painPercent, pain.statusColor);

#if DEBUG
            stringBuilder.SetDefaultColor();
            stringBuilder.AppendFormat(" ({0})", painPercent.ToString("P0"));
#endif

            if (pain.TooMuchPain()) {
                Notifier.Color.RED.AppendTo(stringBuilder);
                stringBuilder.AppendFormat(" ({0} sec)", pain.TimeToRecover().ToString("F1"));
            } else if (pain.analgesia > 0f) {
                Notifier.Color.ORANGE.AppendTo(stringBuilder);
                stringBuilder.AppendFormat(" (+{0})", pain.MaskedPercent().ToString("P1"));
            }

            stringBuilder.SetDefaultColor();
        }

        private void ShowPainkillersEffect(EcsEntity pedEntity, in Health health) {
            if (health.isDead) {
                return;
            }

            ref PainkillersEffect painkillersEffect = ref pedEntity.GetComponent<PainkillersEffect>(out bool painkillersActive);
            if (!painkillersActive) {
                return;
            }

            stringBuilder.AppendEndOfLine();
            Notifier.Color.GREEN.AppendTo(stringBuilder);
            float remainingTime = painkillersEffect.remainingTime;
            stringBuilder.AppendFormat("{0}: {1} sec", localeConfig.PainkillersRemainingTime, remainingTime.ToString("F1"));
            stringBuilder.SetDefaultColor();
        }

        private void ShowBleedingWounds(EcsEntity pedEntity,
                                        ref ConvertedPed convertedPed,
                                        ref Health health,
                                        ref CurrentlyUsingItem currentlyUsing) {
            bool hasBleedings = health.HasBleedingWounds();
            ref Traumas traumas = ref pedEntity.GetComponent<Traumas>(out bool hasTraumas);
            hasTraumas = hasTraumas && traumas.traumas != null && traumas.traumas.Count > 0;
            if (!hasBleedings && !hasTraumas) {
                return;
            }

            stringBuilder.AppendEndOfLine();
            stringBuilder.AppendEndOfLine();
            stringBuilder.SetDefaultColor();
            stringBuilder.Append(localeConfig.Wounds);
            stringBuilder.Append(':');

            if (hasBleedings) {
                CollectBleedings(ref convertedPed, ref health);
            }

            if (hasTraumas) {
                CollectTraumas(ref convertedPed, ref health, ref traumas);
            }

            bleedBuffer.Sort(BLEED_DESC_COMPARISON);
            foreach (BleedDesc bleeding in bleedBuffer) {
                stringBuilder.AppendEndOfLine();
                if (bleeding.toBeBandaged) {
                    stringBuilder.Append("~g~-> ");
                }

                bleeding.color.AppendTo(stringBuilder);

                string bodyPart = !string.IsNullOrEmpty(bleeding.bodyPartLocKey)
                        ? localeConfig.GetTranslation(bleeding.bodyPartLocKey)
                        : "UNKNOWN";

                if (string.IsNullOrEmpty(bleeding.reason)) {
                    stringBuilder.AppendFormat("{0} ({1})", bleeding.name, bodyPart);
                } else {
                    stringBuilder.AppendFormat("{0} ({1}, {2})", bleeding.name, bodyPart, bleeding.reason);
                }

                if (bleeding.toBeBandaged
                    && currentlyUsing.itemTemplate?.effect is BandageItemEffect
                    && currentlyUsing.target == pedEntity) {
                    stringBuilder.AppendFormat(" ~g~({0})", currentlyUsing.ProgressPercent().ToString("P1"));
                }
            }

            stringBuilder.SetDefaultColor();
            bleedBuffer.Clear();
        }

        private void CollectBleedings(ref ConvertedPed convertedPed, ref Health health) {
            foreach (EcsEntity bleedingEntity in health.bleedingWounds) {
                if (bleedingEntity.Has<TraumaInfo>()) {
                    continue;
                }

                ref Bleeding bleeding = ref bleedingEntity.GetComponent<Bleeding>();
                if (!bleeding.isProcessed) {
                    continue;
                }

                Notifier.Color color = GetBleedingColor(ref convertedPed, ref health, ref bleeding);
                bleedBuffer.Add(new BleedDesc(bleeding,
                                              toBeBandaged: health.bleedingToBandage == bleedingEntity,
                                              color));
            }
        }

        private void CollectTraumas(ref ConvertedPed convertedPed, ref Health health, ref Traumas traumas) {
            foreach (EcsEntity traumaEntity in traumas.traumas) {
                if (traumaEntity.IsNullOrDisposed()) {
                    continue;
                }

                ref TraumaInfo traumaInfo = ref traumaEntity.GetComponent<TraumaInfo>(out bool hasTraumaInfo);
                if (!hasTraumaInfo) {
                    continue;
                }

                ref Bleeding bleeding = ref traumaEntity.GetComponent<Bleeding>(out bool hasBleeding);
                Notifier.Color color = hasBleeding
                        ? GetBleedingColor(ref convertedPed, ref health, ref bleeding)
                        : Notifier.Color.ORANGE;

                bleedBuffer.Add(new BleedDesc(traumaInfo,
                                              toBeBandaged: health.bleedingToBandage == traumaEntity,
                                              color));
            }
        }

        private static Notifier.Color GetBleedingColor(ref ConvertedPed convertedPed,
                                                       ref Health health,
                                                       ref Bleeding bleeding) {
            return bleeding.isInternal
                    ? Notifier.Color.RED
                    : health.GetBleedingColor(convertedPed, bleeding.severity);
        }

        private void ShowInventory(ref Inventory inventory, ref CurrentlyUsingItem currentlyUsing, in Health health) {
            if (health.isDead || inventory.items == null || inventory.items.Count < 1) {
                return;
            }

            stringBuilder.AppendLine();
            stringBuilder.Append(localeConfig.YourInventory);

            foreach ((ItemTemplate item, int count) in inventory.items) {
                stringBuilder.AppendEndOfLine();
                stringBuilder.Append(item.GetPluralTranslation(localeConfig, count));

                if (item == currentlyUsing.itemTemplate) {
                    stringBuilder.AppendFormat(" ({0})", currentlyUsing.ProgressPercent().ToString("P1"));
                }
            }
        }

        private void ShowGauge(float targetPercent, in Notifier.Color baseColor) {
            stringBuilder.Append("<C>");
            baseColor.AppendTo(stringBuilder);

            var greyColor = false;
            for (int i = 0, max = 10; i < max; i++) {
                float symbolPercent = (float)(i + 1) / max;
                if (!greyColor && symbolPercent > targetPercent) {
                    Notifier.Color.GREY.AppendTo(stringBuilder);
                    greyColor = true;
                }

                stringBuilder.Append('|');
            }

            stringBuilder.Append("</C>");
        }
    }
}