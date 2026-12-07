**Gunshot Wound 2 (GSW2)** is a realism‑focused damage system for single‑player GTA V.

It simulates **pain, bleeding, trauma, armor penetration and medical treatment** for both the player and NPCs, turning every firefight into a tactical survival scenario instead of a simple health bar race.

---

## What is GSW2?

GSW2 replaces the vanilla GTA V health model with a **wound‑based simulation**:

- **Per‑body‑part damage** – shots to the head, chest, arms, legs and organs are handled differently.
- **Pain system** – pain slows you down, affects accuracy, movement and can knock you into ragdoll.
- **Bleeding and bandaging** – wounds bleed over time; you can bandage or bleed out.
- **Trauma effects** – broken bones, punctured lungs, severed arteries, etc. with unique gameplay consequences.
- **Working armor & helmets** – armor and helmets can stop or reduce damage based on configurable chances.
- **Status & shock** – high pain and severe trauma can leave you barely functional until you treat your wounds or take painkillers.

If you want **grounded, punishing gunplay** that rewards good tactics and medical management, this mod is for you.

---

## Installation

1. **Install prerequisites**
   - Install **[Script Hook V](http://www.dev-c.com/gtav/scripthookv/)**.
   - Install the **[Script Hook V .NET Enhanced](https://github.com/Chiheb-Bacha/ScriptHookVDotNetEnhanced/releases)** build.
   - Install **[LemonUI](https://github.com/LemonUIbyLemon/LemonUI/releases) 2.2 or newer** (required, GSW2 doesn't
     start without it): `LemonUI.SHVDN3.dll` goes
     directly into your GTA V `scripts` folder (not into `scripts\GSW2`). The OpenIV package installs it there for you.
     Keep only one copy of `LemonUI.SHVDN3.dll` under `scripts` — an outdated copy left by another mod can break
     GSW2.
2. **Download GSW2**
   - Grab the latest GSW2 release archive.
3. **Extract the mod**
   - Unpack the archive.
4. **Copy the mod folder**
   - Place the **entire `GSW2` folder** into your GTA V `scripts` folder.  
     If you don’t have a `scripts` folder yet, create one in your GTAV root directory.
5. **Configure the mod**
   - Open the `Configs/*.xml` files (for example `Configs/KeyBinds.xml`) with a text editor.
   - For a detailed explanation of every config file and how they interact, see `CONTENT_README.md` in the same folder.
6. **Launch the game**
   - Start GTAV single‑player.
   - If installed correctly, GSW2 will initialize automatically in the background.
   - You'll see greeting notification when GSW2 will be ready to play.

If the mod doesn’t seem to start, double‑check ScriptHookVDotNet Enhanced and LemonUI are installed,
and verify there are no startup errors in your ScriptHookVDotNet logs.

---

## Gameplay overview

At a high level, here is what GSW2 does in game:

- Tracks **all nearby peds**.
- Intercepts **damage events** for the player and NPCs.
- Determines **hit location + weapon**, then rolls for **armor / helmet interaction**.
- Creates **wounds** that apply:
  - Pain (movement penalties, aim penalties, ragdoll, special ability lockout).
  - Bleeding (gradual health loss until healed or stabilized).
  - Trauma (internal damage, organ failures, critical states).
- Wounds **heal over time**, especially if bandaged, but severe traumas may still be lethal.
- When a ped is fully healed (by med‑packs, trainers, etc.), all active pain, bleedings and traumas are cleared.

Medical Treatment:
- **Bandages:** Essential for stabilization. Applying a bandage reduces the bleeding intensity by 50% and halves the remaining time required for the wound to heal completely.
- **Painkillers:** High-tier combat utility. They mask the pain, so you feel only part of it, and provide a critical
  window where you can **temporarily ignore unconsciousness caused by pain**, keeping you in the fight longer. Your
  wounds keep hurting: when the effect wears off, the pain comes back, and heavy enough wounds can still knock you out.

Currently, GSW2 focuses on **ped and player weapon damage** and **does not handle vehicle weapons**.

---

## 📂 Frequently Asked Questions (FAQ)

### 🛠 Technical Issues & Installation

**Q: My keys conflict with other mods. How can I change them?**\
**A:** All controls are fully rebindable. Check the `Configs/KeyBinds.xml` file to set your preferred keys.

**Q: I think I found a bug with damage calculation. What should I do?**\
**A:** Install the **DEBUG version** of the mod, reproduce the issue, and send your `ScriptHookVDotNet.log` to the developer. The log contains vital data on bone hits and trauma rolls.

### 🩺 Realism & Gameplay Logic

**Q: Why don't headshots kill instantly?**\
**A:** Brain trauma in GSW2 is simulated step by step: the first hit can wound and apply traumas without a guaranteed
kill. By default the **player** uses **`HeadshotBehaviour` = `Realistic`** in `Configs/Player.xml` (death from damage
and bleeding). **NPCs** default to **`SecondHitDeath`** in `Configs/Peds.xml` (instant kill once a lethal Head trauma is
already active and they take another qualifying head hit). For classic one-tap headshots set **`InstantDeath`** in the
relevant config; see the XML comments and `CONTENT_README.md` for all three modes.

**Q: Peds can sometimes survive 10 shots! Is this a bug?**\
**A:** Adrenaline is a powerful thing. Real-life reports show people continuing to fight even with multiple non-vital wounds. If you want more lethal combat, increase the **`DamageMult`** or **`PainMult`** value in `Configs/Wounds.xml`.

**Q: I broke my spine and now I'm paralyzed. What am I supposed to do?**\
**A:** Paralysis is a permanent state in GSW2. You can perform a "mercy kill" on yourself by pressing the **Delete** key. If you find this mechanic too punishing, disable **`RealisticSpineDamage`** in `Configs/Player.xml`.

**Q: The mod is too difficult. How can I make my life easier?**\
**A:** GSW2 is highly customizable. Open `Configs/Player.xml` to adjust your resistance to pain, bleeding speed, and overall health recovery rates.

### 🔫 Weapons & Ballistics

**Q: I changed a weapon model or disagree with the assigned caliber. How can I change it?**\
**A:** All ammunition settings are located in `Configs/Weapons.xml`. Find the ammo type you want (e.g., `Firearm9x19_HP`) and move the weapon's name or hash from its current group to the one you prefer.

**Q: I get the notification "GSW2 couldn't detect a weapon". What should I do?**\
**A:** This means the mod doesn't recognize the weapon in your or peds' hands (common with add-on weapons).\
To fix this:
1. Open `ScriptHookVDotNet.log`.
2. Find the error line and copy the weapon's **hash** (ID).
3. Add this hash to the appropriate category in `Configs/Weapons.xml`.
   *Note:* If the hash appears as **0**, you can simply disable this alert in `Configs/Notifications.xml` by setting the `CantDetectWeaponNotification` option to `FALSE`.

### 🌍 Localization & Contribution

**Q: How can I change the language of the mod?**\
**A:** Open the GSW2 menu (**F5**) → **Settings** → **Language** and pick one, the menu and new notifications switch to
it
immediately. You can also set `Language` in `Configs/Notifications.xml`. By default GSW2 takes the language of the game
(`TakeLanguageFromGame`); choosing a different language in the menu turns that off, choosing the game language turns it
back on. All texts are stored in `GunshotWound2.csv`, you can translate them there.

**Q: How can I help with the mod’s development?**\
**A:** I'm always looking for help! You can contribute to localizations via [our Google Sheets](https://docs.google.com/spreadsheets/d/1TY0nSEJMDmypkYrcVUBlMG3HIAEW075dCOtxXgW5UJ0/edit) or join [our Discord community](https://discord.gg/NSsw7cYhUR) to suggest new features and balance changes.

---

## Default controls

These are the **default** hotkeys (they are defined in `Configs/KeyBinds.xml` and can be changed there):

- **L** – Check yourself
    - **Shift + L** – Check the closest ped.
- **K** – Bandage yourself
    - **Shift + K** – Bandage the closest ped.
- **J** – Use painkillers on yourself
    - **Shift + J** – Use painkillers on the closest ped.
- **Alt + L** – Get / remove helmet.
- **Delete** – Kill yourself (for when you are stuck in an unrecoverable state).
- **End** – Pause / unpause GSW2.
- **F5** – Open / close the GSW2 menu.
    - **Gamepad:** hold **LB** and press **D-pad Right**.
    - In the menu you can see whether GSW2 is working or paused and toggle the pause, examine yourself or the closest
      ped, check your inventory and use items on yourself or the closest ped, get / remove a helmet, give up (same as
      **Delete**, with confirmation), change settings and activate cheats.
  - **Settings:** language, notification categories, help tips, hit and weapon detection notifications, screen
    effects. Changes apply immediately and are saved to `Configs/Notifications.xml` and `Configs/Player.xml`.
    - The menu, **End** and **F5** also work while GSW2 is paused; the other hotkeys don't.

---

## Cheat-codes

- _GSW_HEAL_ - Will instantly heal player
- _GSW_KILL_PLAYER_ - Will instantly kill player
- _GSW_FREE_BANDAGES_ - Will give the player 1-5 bandages
- _GSW_FREE_PAINKILLERS_ - Will give the player 1-5 painkillers
- _GSW_TEST_PED_ - Will create ped for tests

All cheats are also available in the **Cheats** section of the GSW2 menu (unavailable while GSW2 is paused).

---

## Recommended mods

These are optional but pair well with GSW2’s gameplay:

- **Forced First Person Aim** – Keep classic third‑person movement while aiming in first‑person.
- **Gun Recoil** and **Realistic Reload** – More grounded weapon handling and reload behavior.
- **Better Weapon Ragdoll** – Better reactions to crashes and impacts.
- **Euphoria overhauls** (e.g. Bass Dragon’s ERO, RAGEuphoria) – More realistic reactions to being shot.
- **Improvements in Gore** – More believable wound visuals.
- **Pickups** (with `Auto Weapon Pickup = 0`) – Works well with GSW2’s `CanDropWeapon` option in Player.xml.
- **LSPDFR** – If you want to experience GSW2 from the perspective of law enforcement.
- **Dynamic NPC Accuracy** – Configurable accuracy for NPCs.

Always read each mod’s documentation and configure them to avoid overlapping health / injury systems.

---

## Debug build / DEBUG version

- **Who should use it**: The DEBUG build is intended for developers and users who are debugging issues or working on GSW2 itself. Regular players should stick to the normal release build.
- **What it does**: DEBUG builds enable extra logging, on‑screen diagnostic messages and some additional validation checks. This helps track down configuration problems or unexpected behavior, but may slightly reduce performance and clutter the screen / logs.
- **Where to get it**: If a DEBUG package is provided in a release, it will be clearly marked in the download name (for example `GSW2_DEBUG.zip`) or in the release notes. Otherwise, you can compile it yourself from source using the `DEBUG` configuration in the Visual Studio solution.
- **How to use it**: Install the DEBUG build in the same way as the normal release.

---

## Support and community

- **Bug reports** – Use the [issues section at GitHub](https://github.com/SH42913/gunshotwound2/issues).
- **Feedback** - Use the [official GSW2 Discord](https://discord.gg/NSsw7cYhUR).
- **Translations** – Contribute to the [localization table](https://docs.google.com/spreadsheets/d/1TY0nSEJMDmypkYrcVUBlMG3HIAEW075dCOtxXgW5UJ0/edit) and your language will be added in a future release.

---

## Donations

If you enjoy GSW2 and want to support further development:

- Monthly support: [Patreon](https://patreon.com/SH42913) or [Boosty](https://boosty.to/sh42913)
- One‑time support: [Boosty one‑time donation](https://boosty.to/sh42913/donate) or [BuyMeACoffee](https://buymeacoffee.com/sh42913)

<details>
  <summary>All GSW supporters</summary>

- KamilStoch
- Jerry Schell
- Curtis Lobley
- FlyingIceWizard
- kuact
- wu huang
- volc
- Levi
- 明 黎
- Crese1924
- Byron Xu
- Brock
- WhyisMako
- realsubo2
- Alexis Michaud
</details>

Thank you for helping keep the project alive.

---

## Credits

- **ECS / architecture**
  - [Morpeh](https://github.com/scellecs/morpeh) – embedded ECS framework.
  - Libraries and utilities by [Leopotam](https://leopotam.com/).
- **Utilities**
  - [Weighted Randomizer](https://github.com/BlueRaja/Weighted-Item-Randomizer-for-C-Sharp)
- **Inspiration**
  - [Extreme Difficulty Health Realism](https://www.gta5-mods.com/scripts/sob-s-extreme-difficulty-health-realism) by sob (ancestor of GSW).
  - [Injuries](https://www.gta5-mods.com/scripts/injuries) by Zuthara.
  - `More Gore` by IAmJFry.

## Special thanks
- Pleb Masters team for their awesome [Game Data site](https://forge.plebmasters.de/)
- Taran(aka DottieDot) for his [NativeDB](https://nativedb.dotindustries.dev/)
- shoebyron for his bug-reports during GSW2 1.0 Early Access

And thanks to everyone in the community who tests, reports bugs, suggests features and contributes translations.