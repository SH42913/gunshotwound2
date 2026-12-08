## GSW2 Configuration Guide

This document explains **all end‑user configuration files** for Gunshot Wound 2 (GSW2): what each file controls, when you should edit it, and how to do so safely.

All config files live in the `scripts\GSW2` folder of your GTA V directory once the mod is installed: XML configs are
in its `Configs` subfolder, the localization table is next to `GunshotWound2.dll`.

- **XML configs (gameplay & UI):**
  - `Configs\Player.xml`
  - `Configs\Peds.xml`
  - `Configs\Armor.xml`
  - `Configs\BodyParts.xml`
  - `Configs\Weapons.xml`
  - `Configs\Wounds.xml`
  - `Configs\Traumas.xml`
  - `Configs\Inventory.xml`
  - `Configs\Notifications.xml`
  - `Configs\KeyBinds.xml`
- **Localization / text:**
  - `GunshotWound2.csv`

Always **back up files before editing** (copy them somewhere else), especially `Weapons`, `Wounds` and `Traumas` which strongly affect balance.

---

## General editing tips

- **Editor**: Use a text editor that preserves UTF‑8 and XML (e.g. Notepad++, VS Code).
- **Booleans**: Values like `TRUE` / `FALSE` are not case‑sensitive.
- **Enums**: Some options (e.g. `HeadshotBehaviour`) use named values; spelling is not case‑sensitive unless noted
  otherwise.
- **Numbers**: Use a dot for decimals, e.g. `0.5`, not `0,5`.
- **Keys must match**: `Key=""` attributes are referenced across multiple files. Never change a `Key` unless you also update every reference to it.
- **Hashes & weapon names**: Weapon config uses GTA weapon names (e.g. `PISTOL`, `VEHICLE_WEAPON_ROTORS`). GSW2 supports `WEAPON_`, `VEHICLE_WEAPON_` and `GADGET_` prefixes. If you add a weapon from another mod, use the correct hash/name from that mod’s documentation.

If GSW2 stops working after an edit, restore your backup and re‑apply changes in smaller steps.

---

## `Configs\Player.xml` – player behavior and difficulty

**Purpose**: Controls how **the player** is treated by the wound system – death rules, self‑healing, pain, screen FX, and special options like slow‑motion.

**Key options (examples):**
- `UseVanillaHealthSystem`:  
  - `FALSE` – use GSW2’s wound system (recommended).  
  - `TRUE` – fall back to GTA’s default health for the **player**.
- `PoliceCanForget`: Whether cops can lose aggro when you fall unconscious.
- `PedsWillIgnoreUnconsciousPlayer`: Whether enemies stop attacking when you’re knocked out.
- `CanDropWeapon`: If `TRUE`, you may drop your weapon on arm injuries or unconsciousness.
- `HeadshotBehaviour`: How **head hits** kill the player. Configured only in this file (NPCs use `Peds.xml`). Default: *
  *`Realistic`**.
  - **`Realistic`**: First head shot applies normal wounds and traumas; no forced instant kill. A second Head trauma
    while head injury is already active still only adds damage/bleeding (no automatic execution).
  - **`InstantDeath`**: First registered hit on the **head** body part kills immediately (classic one‑tap headshot).
  - **`SecondHitDeath`**: First hit like `Realistic`; if a **Head** trauma effect is already active (`SkullFracture`,
    `BleedingInHead`, `PenetratingSkullFracture` in `Traumas.xml`), the next qualifying head trauma forces instant
    death (same as default NPC behavior).
- `RealisticSpineDamage`: Controls whether spine hits cause permanent ragdoll or just limb damage.
- `PainSlowMo`: Enables **pain slow‑motion**: time slows down based on the player's pain level.
  - Negative value (default `-1`) disables this feature.
  - Positive value like `0.7` means time never slows below 70% normal speed.
- `UseScreenEffects`: Enable/disable PostFX (screen effects) for immersion. Can also be toggled in the GSW2 menu
  (**Settings**).
- `PainShockThreshold`: Pain value at which you fall unconscious.
- `StressAnalgesia`: Adrenaline pain masking after an injury (`0`–`0.9`, e.g. `0.55` = you feel only 45% of the real
  pain). Every wound or trauma restores it to full strength, then it fades out (`StressAnalgesia` in
  `Wounds.xml`). When it fades, the real pain comes back and can cause pain shock.
- `PainRecoverySpeed`, `BleedHealSpeed`: Speeds for pain relief and natural wound closure.
- `<SelfHealing Rate="" LimitWithTraumas=""/>`:
  - `Rate`: Speed of passive healing while you have no bleeding. Can't be negative: a negative value logs a warning
    and falls back to `0`.
  - `LimitWithTraumas`: While you have any trauma (even without bleeding), self‑healing stops at this share of max
    health (default `0.5`). `0` blocks self‑healing completely, `1` removes the limit. Values outside `0`–`1` log a
    warning and fall back to `0.5`.
  - If the node is missing, self‑healing is disabled and a warning is logged.
- `HelmetCost`: Money required to buy a helmet via the hotkey (see KeyBinds).
- `RampagePainMult`: Pain multiplier while in GTA’s Rampage mode.

**Typical tweaks:**
- Make the game **less punishing**:
  - Slightly increase `SelfHealing` `Rate` and `BleedHealSpeed`.
  - Increase `PainShockThreshold` so you can withstand more pain before blacking out.
  - Set `UseScreenEffects` to `FALSE` if the visuals are too strong.
- Make the game **more hardcore**:
  - Set `HeadshotBehaviour` to `InstantDeath` (or `SecondHitDeath` if you only want a follow‑up shot to finish).
  - Lower `PainShockThreshold`.
  - Reduce `SelfHealing` `Rate` and `BleedHealSpeed`.

After editing, save the file and restart GTA V to ensure changes are applied cleanly.

---

## `Configs\Peds.xml` – NPC behavior and difficulty

**Purpose**: Controls how **other peds/NPCs** are simulated: who is affected by GSW2, how quickly they die or recover, and how they move when injured.

**Key options (examples):**
- `UseVanillaHealthSystem`:  
  - `FALSE` – peds use GSW2’s wound system (recommended).  
  - `TRUE` – revert peds back to vanilla GTA health.
- `HeadshotBehaviour`: How **head hits** kill NPCs. Independent from the player setting. Default: **`SecondHitDeath`**.
  - **`Realistic`**: No guaranteed instant kill; targets die from wounds, pain and bleeding.
  - **`InstantDeath`**: First head hit kills immediately — good for story missions or faster shootouts.
  - **`SecondHitDeath`**: First hit can leave the ped alive with head trauma; the next Head trauma while that effect is
    active kills instantly (legacy GSW2 default for peds).
- `ShowFullHealthInfo`: Show full wound/health panel when checking peds (`TRUE`) or a simplified version (`FALSE`).
- `DontActivateRagdollFromBulletImpact`: If `TRUE`, bullets won’t trigger extra ragdoll from impacts (may override Euphoria mods).
- `RealisticSpineDamage`: Determines permanent ragdoll behavior when spine is hit.
- `ClosestPedRange`: Distance (in meters) used for “closest ped” actions (bandage, check, etc.).
- `Targets`: Relationship flags (`COMPANION`, `RESPECT`, `LIKE`, `PEDESTRIAN`, `NEUTRAL`, `DISLIKE`, `HATE`) controlling which peds GSW2 affects.
- `PainShockThreshold`: Range of pain threshold for peds.
- `StressAnalgesia`: `Min`/`Max` range of adrenaline pain masking (`0`–`0.9`). Every ped gets its own constant value
  in this range, so some peds keep fighting with wounds and some fall quickly.
- `CustomHealth`, `CustomAccuracy`, `CustomShootRate`:
  - Set `Min`/`Max` to `-1` to keep GTA’s default values.
  - Otherwise, peds get random values within the configured range.
- `<SelfHealing Rate="" LimitWithTraumas=""/>`, `PainRecoverySpeed`, `BleedHealSpeed`: Same concepts as player, but for
  NPCs.
- `MaleStatusMoveSets`, `FemaleStatusMoveSets`: GTA walking animations for warning/distressed/critical states (semicolon‑separated lists).

**Typical tweaks:**
- **Performance‑oriented / lighter:** Set `UseVanillaHealthSystem` to `TRUE` while leaving the player on GSW2.
- **Faster story / mission kills:** Set `HeadshotBehaviour` to `InstantDeath` for NPCs (player can stay on `Realistic`
  or match).
- **Increased realism for shootouts:**
  - Set `CustomHealth` to something like `Min="50" Max="100"`.
  - Lower `CustomAccuracy` and `CustomShootRate` so NPCs aren’t perfect marksmen.
- **Who is affected:** Toggle `COMPANION` and `RESPECT` to decide if friendly units (e.g. LSPDFR partners) should be fully simulated.

---

## `Configs\Armor.xml` – armor levels and helmets

**Purpose**: Defines **NIJ-style armor classes**, which body parts they cover, and which helmet props count for head
protection when GSW2 calculates armor saves and blunt trauma through the vest.

**Default levels (NIJ Standard‑0101.06 naming):**

| `Key`      | `MaxValue` (GTA armor ≤) | Ammu-Nation purchase    |
|------------|--------------------------|-------------------------|
| `TypeIIA`  | 20                       | 20                      |
| `TypeII`   | 40                       | 40                      |
| `TypeIIIA` | 60                       | 60                      |
| `TypeIII`  | 80                       | 80                      |
| `TypeIV`   | 100                      | 100                     |
| `Special`  | 200                      | Mission armor above 100 |

`MaxValue` is the **upper bracket** for classifying a ped’s current armor points (`TryGetArmorLevel`). It is not a
durability cap by itself—hits still subtract `ArmorDamage` from the ped’s armor value.

**Key options:**

- `MinimalChanceForArmorSave`: Floor for save probability when armor is worn down but still above 0 (default `0.1` =
  10%).
  - Higher values = armor saves more often at low remaining armor.
  - If the ped’s armor is **at or above** the `MaxValue` of the weapon’s `SafeArmorLevel`, that ammo **cannot penetrate
    ** (always stopped when the hit zone is covered).
  - Below that threshold, save chance scales roughly with `currentArmor / SafeArmorLevel.MaxValue` (see `ArmorChecker`).
- `HelmetPropIndexes`: List of GTA **prop indices** that count as helmets (head uses `HelmetSafeChance` from weapons,
  not these levels).
- `<Levels>` / each `<Level>`:
  - `Key`: Internal ID referenced from `Weapons.xml` (`SafeArmorLevel="TypeIII"`, etc.).
  - `ShortDesc`: Label shown in the ped status HUD (not localized—edit the string directly, like weapon `ShortDesc`).
  - `TestRound`: Cartridge name shown in the save-chance line (`Armor stops {TestRound} with chance …`). Use a
    `ShortDesc` from `Weapons.xml` that stands in for the NIJ 0101.06 test round.
  - `Parts`: Semicolon‑separated body parts covered (`Chest;Abdomen;LeftShoulder;...`). Hits outside this list ignore
    the vest.
  - `MaxValue`: Upper armor point bound for this class (levels must stay sorted ascending).
  - `TraumaPadEfficiency`: Fraction of `ArmorDamage` converted into blunt trauma when the vest **stops** the hit (
    remainder is absorbed).

**Typical tweaks:**

- Adjust `MaxValue` brackets to match your armor mods or GTA tuning.
- Change `ShortDesc` for clearer NIJ labels or your own language.
- Edit `Parts` for different vest cuts (e.g. add shoulders only on hard plates).
- Add a level by copying `<Level>`, set a new `Key` and `MaxValue`, then point ammo profiles at it in `Weapons.xml` (
  e.g. `SafeArmorLevel="TypeIII"`).

---

## `Configs\BodyParts.xml` – hitboxes and trauma tables

**Purpose**: Defines **body regions**, which GTA bones they include, how much damage/bleeding/pain they take, and which traumas are likely for each type of impact.

**Key concepts:**
- `<BodyPart>` attributes:
  - `Key`: Internal ID (`Head`, `Neck`, `Chest`, `Abdomen`, `Pelvis`, etc.).
  - `LocKey`: For in‑game text (links to `GunshotWound2.csv`).
  - `Bones`: Semicolon‑separated GTA bone names forming the hit area.
  - `TangentialWoundThreshold`: How “grazing” a hit must be to count as tangential.
  - `DamageMult`, `BleedMult`, `PainMult`: Multipliers applied to all wounds in this part.
  - `TraumaChance`: Base chance to apply trauma when a wound is created.
  - `IgnoreWeaponTraumaChanceForPenetratingWounds`: If `TRUE`, penetrating wounds always use body‑part trauma weights instead of weapon trauma chance.
- `<BluntTraumas>` / `<PenetratingTraumas>`:
  - Lists of `<Trauma Key="..." Weight="..."/>` that reference `Configs\Traumas.xml`.
  - `Weight` controls randomness – higher weights = more likely trauma.

**Typical tweaks:**
- Increase `PainMult` or `BleedMult` for specific parts to emphasize their importance (e.g. more deadly pelvis shots).
- Adjust trauma weights to make certain injuries more or less common.
- Advanced use: Add new `BodyPart` entries for custom hit groups (requires careful bone selection).

---

## `Configs\Weapons.xml` – weapon categories and damage models

**Purpose**: Maps **GTA weapons** to realistic ballistic profiles: damage, bleeding, pain, armor interaction and wound types.

**Top‑level options:**
- `MaxDamageDelay`: Max allowed delay in milliseconds between the game's damage record time and hit detection. Larger values may cause incorrect weapon detection; smaller values may treat some hits as fall damage instead of weapon damage.
- `FallbackToFallDamage`: When `TRUE` (default), if weapon detection fails for a ped that is falling or in ragdoll, GSW2 treats it as fall damage. Set to `FALSE` for debugging when weapon detection misclassifies hits.
- `SpecialStunDamage`:
  - `Enabled`: If `TRUE`, stun damage (like Taser) always causes unconsciousness based on `StunPainPercent`.
  - `StunPainPercent`: Pain applied relative to max pain (e.g. `1.15` = 115%).
- `CleanLastDamageFromPed`:
  - Compatibility flag for other damage‑tracking mods (`MoreGore`, etc.).
  - Leave `TRUE` unless another mod requires it off.
- `<IgnoreSet>`:
  - Groups of non‑standard damage sources the mod **ignores** (explosions, gas, sharks, etc.).
  - Each child (`Explosives`, `Projectiles`, `Launchers`, etc.) has a `Hashes` attribute with semicolon‑separated names/hashes.

**Weapon entries:**
- Each weapon profile is an element like `<Firearm9x19_HP>`, `<Firearm12GA_00Buck>`, etc., with attributes:
  - `ShortDesc`: In‑game short text for ammo type.
  - `DamageMult`, `BleedMult`, `PainMult`: Scaling for all wounds generated by that ammo.
  - `ChanceToCauseTrauma`: Base chance to apply a trauma from `Configs\Traumas.xml`.
  - `SafeArmorLevel`: Armor `Key` from `Configs\Armor.xml` that this round is rated against. At **full**
    `MaxValue` for that level, the vest always stops the round (if the body part is covered). Weaker armor or partial
    durability can still allow penetration or heavy blunt trauma.
  - `ArmorDamage`: How much armor durability is removed on hit.
  - `HelmetSafeChance`: Probability that a helmet saves the head.
- Child elements:
  - Weapon mappings like `<Pistols Hashes="PISTOL;SNSPISTOL;..."/>`, `<SMGs .../>`, `<Shotguns .../>`, `<Rifles .../>`, etc.
  - `<TakedownWound Key="..."/>`: Wound applied when a “takedown” hit happens.
  - `<TangentialWound Key="..."/>`: Wound for grazing hits.
  - `<Wounds>` list:
    - `<Wound Key="LaceratingGsw" Weight="50"/>` etc., referencing keys in `Configs\Wounds.xml`.

**Falls, run-overs and car crashes** (special entries `LightFall`, `HardFall`, `LightRunOverCar`, `HardRunOverCar`,
`CarCrash`):

- `MinSpeed`: Speed (m/s) from which this entry is used.
- `HitsExponent` (`HardFall`, `HardRunOverCar`, `CarCrash`): How the number of hits grows with speed. Hits = (speed /
  `MinSpeed`) ^
  `HitsExponent`, capped at 20. `2` (default in the config) follows impact energy, which grows with the square of speed:
  a 10 m fall gives 4 hits, a 20 m fall gives 8. `1` (default when the attribute is missing) gives linear growth.
- `VehMassReference` (`HardRunOverCar`): Vehicle mass that counts as 1×; heavier vehicles add more hits.
- `ReferenceSpeed` (`CarCrash`): Player speed (m/s) right before hitting a wall or a tree that counts as one hit. With
  `HitsExponent` the hits are (speed / `ReferenceSpeed`) ^ `HitsExponent`, capped at 20: with `ReferenceSpeed="10"` and
  `HitsExponent="2"` a crash at 50 km/h gives 2 hits, at 100 km/h — 8. NPCs always get one hit.

**Adding support for a new weapon (from another mod):**
1. Identify the weapon’s hash/name (from the weapon mod).
2. Decide which existing ammo profile best matches (e.g. another 9x19 pistol).
3. Add the weapon’s hash to the appropriate group:
   - Example: add `MYMOD_PISTOL` into an existing `<Pistols Hashes="...;MYMOD_PISTOL;"/>`.
4. If the ammo is unique, duplicate a similar element, change:
   - Element name (`<FirearmMyCustomAmmo>`).
   - `ShortDesc`, `DamageMult`, `BleedMult`, `PainMult`, `ChanceToCauseTrauma`, `SafeArmorLevel`, `ArmorDamage`, `HelmetSafeChance`.
   - Wound weights if desired.
5. Keep all keys used in `Wounds` and `TakedownWound` synchronized with `Configs\Wounds.xml`.

---

## `Configs\Wounds.xml` – wound types and global multipliers

**Purpose**: Defines **base wound templates** (bruises, cuts, gunshot types) and global multipliers that apply to every wound.

**Global settings:**
- `<BleedingEffects>`: Editable particle effects shown at wound hit positions.
  - `<Penetrating>` and `<Blunt>` each contain `<Particle Asset="" Effect="" Severity=""/>` entries.
  - `Severity` is the minimum bleeding severity to activate that particle (e.g. `0.55` for severe, `0.2` for moderate).
- `<BloodPools GrowTimeScale="">`: Blood pool particles on the ground. `GrowTimeScale` is an overall modifier; each `<Particle>` has `Asset`, `Effect` and `GrowTime`. If no particles are defined, blood pools are disabled.
- `<GlobalMultipliers DamageMult="" BleedMult="" PainMult=""/>`:
  - Multiply all wound damage/bleed/pain values.
  - Example: `BleedMult="2.0"` doubles bleeding from all wounds.
- `<GlobalDeviations Damage="" Bleed="" Pain=""/>`:
  - Adds random variation ±X% to each new wound.
  - Example: `Damage="0.2"` => ±20% randomization.
- `<Takedown .../>`:
  - Defines wound behavior for heavy melee takedowns (ragdoll duration and multipliers).
- `UseCustomUnconsciousBehaviour`:
  - When `TRUE`, peds use varied unconscious animations instead of simple ragdoll.
- `<StressAnalgesia FadeTime=""/>`:
  - Timing of adrenaline pain masking. Every wound restores it to full strength, then it fades out linearly over
    `FadeTime` seconds (default `30`). The more the real pain exceeds the threshold, the sooner pain shock comes. The
    strength itself is `StressAnalgesia` in `Player.xml` and `Peds.xml`.
- `PainfulWoundPercent`, `RagdollOnPainfulWound`:
  - Determine when a wound is considered painful enough to trigger short ragdoll.

**Wound templates:**
- Each `<Wound>` defines:
  - `Key`: Internal ID (used by body parts and weapons).
  - `LocKey`: Text key for notifications.
  - `IsBlunt`: Whether it is blunt trauma (vs cutting/penetrating).
  - `CanCauseTrauma`: If `TRUE`, can trigger traumas from `Traumas.xml`.
  - `Damage`, `Pain`, `Bleed`: Base values before multipliers.

Here you can globally **rebalance** how dangerous certain wound types are (e.g. increase bleeding from `AvulsiveGsw`, reduce pain from bruises, etc.).

---

## `Configs\Traumas.xml` – specific internal injuries

**Purpose**: Defines **named traumas** (fractures, organ damage, arterial bleeds) and their damage/pain/bleeding behavior.

**Trauma entries:**
- Each `<Trauma>` includes:
  - `Key`: Internal ID used by `BodyParts.xml` (`Trauma Key="..." Weight="..."`).
  - `LocKey`: Text key referencing `GunshotWound2.csv`.
  - `Damage`, `Pain`, `Bleed`: Per‑second (or per‑tick) effects.
  - Optional `Effect`: High‑level effect category (`Head`, `Spine`, `Heart`, `Lungs`, `Abdomen`, `Legs`, `Arms`, etc.).
  - Optional `EffectMessage`: Whether a dedicated message is shown (`TRUE`/`FALSE`).
  - Optional `PainRateWhenMoving`, `PainRateWhenRunning`, `PainRateWhenAiming`: Additional pain gained based on activity.
  - Optional `InternalBleeding` (`TRUE`/`FALSE`, default `FALSE`): How the trauma bleeds.
    - `TRUE`: internal bleeding. It doesn't stop by itself, can't be bandaged, blocks self‑healing and is removed only
      by a full heal. In the default config every trauma with `Bleed` above `0` except `NasalFracture` uses it.
    - `FALSE`: regular bleeding. It slowly stops by itself and can be bandaged; the trauma stays on the list after
      that.
    - `Bleed="0"` means the trauma doesn't bleed at all.

**Usage:**
- `BodyParts.xml` references these trauma keys under `<BluntTraumas>` and `<PenetratingTraumas>`.
- `Weapons.xml` can also indirectly cause trauma via `ChanceToCauseTrauma` and `CanCauseTrauma` on wounds.

You can:
- Increase or decrease lethality of specific injuries (e.g. `HeartInjury`, `GreatVesselBleed`).
- Tune how much certain traumas hurt while moving vs standing still.

Avoid renaming `Key` values unless you update every reference in `BodyParts.xml`.

---

## `Configs\Inventory.xml` – medical items and loadouts

**Purpose**: Defines **medical items** (what they do, how long they take to use, which animations play) and controls
**how they are given and consumed**.

**Key options:**
- `<BlipsToMedkits>`:
  - `Value`: Enable/disable map blips to medkits.
  - `RefreshTime`: How often the game scans for medkits around the player.
  - `ModelName`: GTA model name used to identify medkits.
- `DontSpendMedicalItemsInEmergencyVehicles`:
  - When `TRUE`, using items inside emergency vehicles does not consume them (convenient for LSPDFR).
- `<DefaultLoadout>`:
  - Items all characters receive when they gain an inventory.
- `<MedkitLoadout>`:
  - Items you gain when you pick up a medkit.
- `<EmergencyVehicleLoadout>`:
  - Items granted the first time you enter an emergency vehicle.
  - Every loadout is a list of `<Item Key="" Count=""/>`: `Key` must match an item from `<Items>`, `Count` must be
    at least `1`.
- `<Items>`: definitions of all items, one `<Item>` per item:
  - `Key`: Unique item id. Used in loadouts and in the cheat `GSW_FREE_<KEY>` (e.g. `GSW_FREE_BANDAGES`, gives
    1–5 items). Keys are case-insensitive.
  - `PluralKey`: Localization key for the item count in `GunshotWound2.csv`, `{0}` is replaced by the count
    (e.g. `Inventory.Bandages.Plural` → `{0} bandages`).
  - `ProgressKey` (optional): Localization key for the progress text shown in Check (`L`) while the item is used.
  - `UseDuration`: Time in seconds to use the item (greater than `0`).
  - `<SelfAnimation Dict="" Name=""/>`: Animation played when you use the item on yourself.
  - `<OtherAnimation Dict="" Name=""/>`: Animation played when you use the item on another ped.
  - `<OtherRagdollAnimation Dict="" Name=""/>`: Animation played when another ped lies on the ground.
  - `<Effect Type="" .../>`: What the item does. `Type` selects the behaviour, other attributes are its parameters.
    A missing parameter takes its default value:
    - `Type="Bandages"`: bandages the most severe bleeding of the target (internal bleeding from traumas can't be
      bandaged).
      - `SeverityMult`: Bleeding severity multiplier (`0`–`1`, default `0.5`).
    - `Type="Painkillers"`: masks pain. The real pain from wounds keeps accumulating and recovering as usual, the
      target only feels part of it. When the effect ends, the masked pain comes back.
      - `PainReduction`: Share of pain the target doesn't feel (`0`–`0.9`, default `0.5`). Pain shock happens when
        the real pain exceeds `PainShockThreshold / (1 - PainReduction)`, so painkillers don't protect from heavy
        wounds.
      - `Duration`: How long the effect lasts in seconds, including `FadeTime` (greater than `0`, default `90`).
      - `FadeTime`: During the last seconds of the effect it fades out linearly (`0`–`Duration`, default `10`). If the
        real pain is above the threshold when it fades, the target falls into pain shock.
      - `Rate`: Extra pain points removed per second, an optional gameplay bonus (not less than `0`, default `0`).
      - Stun works under painkillers as usual.

**Hotkeys** from `KeyBinds.xml` use fixed item keys: `BandagesSelfKey`/`BandagesClosestKey` use `Bandages`,
`PainkillersSelfKey`/`PainkillersClosestKey` (and the painkillers QTE) use `Painkillers`. Don't rename these two keys,
otherwise the hotkeys stop working.

**Adding an item** with an existing effect (e.g. stronger painkillers):

1. Add an `<Item>` to `<Items>` with a new `Key` and `<Effect Type="Painkillers" .../>` with your parameters.
2. Add its `PluralKey` (and `ProgressKey`, if used) rows to `GunshotWound2.csv`.
3. Add the item to the loadouts where it should appear.

The new item can be obtained from loadouts and the `GSW_FREE_<KEY>` cheat. A new hotkey or a new effect type requires
code changes.

If an item is configured incorrectly (unknown `Type`, missing animation, unknown key in a loadout, parameter out of
range), GSW2 doesn't start and writes the reason to `ScriptHookVDotNet.log`.

You can customize **how generous** the system is with medical supplies and how strong each item feels.

---

## `Configs\Notifications.xml` – language and UI messages

**Purpose**: Configures **language**, helper tips and which notification categories are shown.

**Key options:**
- `<CantDetectWeaponNotification Enabled=""/>`: When `TRUE`, shows a notification when GSW2 cannot detect which weapon caused damage (useful for debugging or mod compatibility).
- `<Language Value="EN"/>`:
  - Supported codes: `EN,RU,DE,FR,PL,KR,PT-BR,SPA,SWE,JP,ZH-HK,ZH-CN,FA,FI` (and potential future updates).
  - This both picks a language and must match a column in `GunshotWound2.csv`.
- `<TakeLanguageFromGame Value="TRUE"/>`: When `TRUE`, GSW2 replaces `Language` with the game language on start (if
  there is a translation for it).
- `<HelpTips Enabled="" TipDurationInSec="" MinIntervalInSec="" MaxIntervalInSec=""/>`:
  - Toggle contextual helper tips and how often they appear.
- `<HitNotification Enabled="TRUE"/>`: Show hit markers (body part + wound).
- `<Info Value="TRUE"/>`: Info notifications like “Totally healed”, “Picked up items”, etc.
- `<OtherPeds Value="TRUE"/>`: Messages about other peds (e.g. “He coughs up blood”).
- `<Wounds Value="TRUE"/>`: Player’s wound notifications.
- `<Critical Value="TRUE"/>`: Important messages about serious injuries, armor penetration, etc.

If you want a **minimal HUD/UI**, you can set some of these flags to `FALSE` while keeping the simulation intact.

**Changing from the in-game menu:** GSW2 menu → **Settings** toggles `Info`, `OtherPeds`, `Wounds`, `Critical`,
`HelpTips` (`Enabled`), `HitNotification`, `CantDetectWeaponNotification` and `UseScreenEffects` of
`Configs\Player.xml`. A change applies immediately and is written to the file at once: only the attribute is
replaced, comments and other values are kept. **Settings → Language** writes `Language` and `TakeLanguageFromGame`:
`TRUE` if the chosen language is the game language, `FALSE` otherwise (so the game language doesn't override the choice
on the next start).

---

## `Configs\KeyBinds.xml` – hotkeys

**Purpose**: Defines all in‑game **keyboard shortcuts** used by GSW2.

**How it works:**
- Each entry corresponds to an action:
  - `<CheckSelfKey>`, `<CheckClosestKey>`, `<BandagesSelfKey>`, `<BandagesClosestKey>`,
    `<PainkillersSelfKey>`, `<PainkillersClosestKey>`, `<DeathKey>`, `<GetHelmetKey>`, `<PauseKey>`, `<MenuKey>`.
- Attributes:
  - `KeyCode`: Keyboard key (e.g. `L`, `K`, `J`, `Delete`, etc.).
  - `Modifiers`: Optional `Shift`, `Alt`, `Control` (can be combined with `;` if needed).

**Examples (defaults):**
- `CheckSelfKey` – `L`
- `CheckClosestKey` – `L` + `Shift`
- `BandagesSelfKey` – `K`
- `BandagesClosestKey` – `K` + `Shift`
- `PainkillersSelfKey` – `J`
- `PainkillersClosestKey` – `J` + `Shift`
- `GetHelmetKey` – `L` + `Alt`
- `DeathKey` – `Delete`
- `PauseKey` – `End`
- `MenuKey` – `F5` (opens/closes the GSW2 menu)

To **disable** a key, you can remove its `KeyCode` or the whole element (see comment in the file).  
Always make sure new bindings do not conflict with other mods that also use ScriptHookVDotNet hotkeys.
Hotkeys stay active while the GSW2 menu is open, so don't bind them to menu navigation keys
(arrows, `Enter`, `Backspace`, `Escape`, NumPad keys).
While GSW2 is paused only `PauseKey`, `MenuKey` and `MenuGamepad` work; the other hotkeys are ignored until the pause is
removed.
While the player can't control the character (e.g. cutscenes) only `PauseKey` works; the menu doesn't open then.

**Gamepad:** `<MenuGamepad Hold="..." Press="..."/>` opens/closes the menu with a gamepad combination:
hold `Hold` and press `Press`. Values are GTA `Control` names (e.g. `FrontendLb`, `FrontendRb`, `FrontendRight`,
`FrontendDown`, `FrontendX`). `Hold` is optional; remove `Press` (or the element) to disable it. Gamepad hotkeys
only react while the gamepad is the active input device. Default: hold `FrontendLb` (LB) + press `FrontendRight` (D-pad
Right).
An unknown control name stops config loading with an error.

---

## `GunshotWound2.csv` – localization table

**Purpose**: Stores **localized texts** used by GSW2: notification messages, body part names, trauma/wound texts, etc.
Armor class names are **not** taken from the CSV—they use `ShortDesc` in `Configs\Armor.xml`.

**Structure:**

- First row defines columns: `KEY,EN,RU,DE,FR,PL,KR,PT-BR,SPA,SWE,JP,ZH-HK,ZH-CN,FA,FI`.
- Every subsequent row has:
  - `KEY`: Symbolic name used by XML `LocKey` attributes (e.g. `HelmetProtectedYou`, `BodyParts.Head`,
    `Wounds.Gsw.Grazing`).
  - One cell per language with the translated text.

**How it connects to XML:**

- XML configs use `LocKey` for localized strings (wounds, traumas, body parts, notifications). Weapon and armor *
  *display names** in config UIs use `ShortDesc` on the XML element instead.
- `Configs\Notifications.xml` selects which language column to display via `<Language Value="..."/>`.

**Editing recommendations:**
- You can:
  - Fix typos or phrasing in your language.
  - Add translations to languages you speak.
  - Create your own language column (e.g. `IT`) and switch `Language` to that code (if you add it consistently).
- Do **not**:
  - Change the `KEY` column unless you update all `LocKey`/`LocText` references in XML.
  - Remove rows that are still referenced from configs.

For major translation contributions, you can also use the shared spreadsheet referenced in `README.md`.

---

## Safe workflow for customizing GSW2

1. **Back up** all XML and the CSV before making any changes.
2. Change **one area at a time**:
  - Difficulty → `Player`, `Peds`, `Wounds`, `Traumas`.
   - HUD / messages → `Notifications`, `KeyBinds`, `GunshotWound2.csv`.
   - Ballistics / armor → `Weapons`, `Armor`, `BodyParts`.
   - Medical items → `Inventory`.
3. **Test in‑game**:
   - Load a save, fire a few weapons, observe wounds, traumas, and notifications.
   - If something feels off, revert or adjust gradually.
4. If the mod fails to start or behaves strangely:
   - Restore the last known‑good backup.
   - Re‑apply your edits in smaller steps to find the problematic change.

With these files you can completely tune GSW2’s realism, difficulty, and presentation without recompiling any code.

