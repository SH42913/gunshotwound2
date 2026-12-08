## GSW2 – Technical overview (for developers)

### Tech stack

- **Language / runtime**: C# targeting **.NET Framework 4.8** (ScriptHookVDotNet-compatible)
- **Game**: Grand Theft Auto V, single-player
- **Scripting bridge**: `ScriptHookV` + **ScriptHookVDotNet Enhanced** for day-to-day builds (SHVDN Nightly optional)
- **ECS framework**: Embedded fork of `Morpeh` ECS (included in this repo)
- **Menu UI**: `LemonUI.SHVDN3` 2.2.0 (NuGet, `packages.config`), shipped as a separate DLL

### Repository / folder layout (summary)

- `GunshotWound2/` – main mod source code (systems, components, config handling, UI; in-game menu in `Menu/`,
  see [Menu](#menu)).
- `Morpeh/` – embedded ECS library source.
- `Build/` – MSBuild `Shvdn.*` (restore references) and `Deploy.*` (copy build output to your GTA `scripts\GSW2` folder).
- `tools/` – `update-shvdn.ps1` to bump the pinned SHVDN release in `Shvdn.props`.
- `.shvdn/` – local cache of restored SHVDN binaries (created on first build; listed in `.gitignore`).
- `README.md` – player-facing description, install guide, hotkeys.
- `DEV_README.md` – this technical overview for developers.

### Solution / projects

- **`GunshotWound2`**  
  Main game script project.
  - Contains gameplay logic for wounds, bleeding, pain, armor, trauma, UI and config handling.
  - Compiles to a `.dll` loaded by ScriptHookVDotNet inside GTAV.

- **`Morpeh`**  
  ECS support library.
  - Included as a separate project in the same solution.
  - Provides ECS primitives (`World`, `Entity`, `Component`, `System` etc.) used by `GunshotWound2`.

### Build configurations (SHVDN variant)

- **Debug** / **Release** — compile against **Enhanced** (`SHVDN_ENHANCED`), restore from `.shvdn\Enhanced\…`.
- **Debug_Nightly** / **Release_Nightly** — compile against **Nightly** (`SHVDN_NIGHTLY`); pin tag/SHA256 via `tools/update-shvdn.ps1 -Target Nightly` first.

References from the restored folder (`Private=False`, not copied to `scripts\GSW2` on deploy):

- **Enhanced** — `ScriptHookVDotNet.asi` (API) + `ScriptHookVDotNet3.dll`
- **Nightly** — `ScriptHookVDotNet.dll` (API reference at build time only) + `ScriptHookVDotNet3.dll`; OIV ships `ScriptHookVDotNet-Loader.asi` + `ScriptHookVDotNet3.dll`

### NuGet packages (`packages.config`)

`GunshotWound2/packages.config` → `packages\` (gitignored): `WeightedRandomizer`, `LemonUI.SHVDN3`. Rider / Visual
Studio
restore them automatically; `dotnet msbuild -t:restore` does **not** restore `packages.config` projects. Without an IDE
use
`nuget restore GunshotWound2.sln`, or unpack the `.nupkg` from nuget.org into `packages\<Id>.<Version>\`.

`LemonUI.SHVDN3` declares a NuGet dependency on `ScriptHookVDotNet3` — it is intentionally **not** installed: the
project
references the pinned SHVDN binaries from `.shvdn\` (SHVDN Enhanced binds the 3.6 reference to its 3.9 API at runtime).

**LemonUI location in the game**: `<game>\scripts\LemonUI.SHVDN3.dll`, **not** `scripts\GSW2\`. SHVDN loads every
managed
DLL under `scripts\` (recursively) and resolves a missing dependency by the first file with a matching name, ignoring
the
version — two copies (ours and another mod's) would shadow each other. Deploy and the OIV installer follow this rule.

### SHVDN reference assemblies (build)

SHVDN **is not stored in git**. Versions are pinned in `Build/Shvdn.props`.

1. **First build** – MSBuild runs `RestoreShvdn` before resolving references: downloads the release `.zip` from GitHub, verifies SHA256, unpacks to `.shvdn\<Target>\<Tag>\`.
2. **Bump SHVDN version** – from repo root:
   ```powershell
   .\tools\update-shvdn.ps1 -Target Enhanced -Tag v1.1.0.6
   ```
   Then delete the old cache folder under `.shvdn\<Target>\` if the tag changed, and rebuild.
3. **Nightly** – pin with `update-shvdn.ps1 -Target Nightly -Tag <nightly-tag>` before using `Debug_Nightly` /
   `Release_Nightly`.
4. **API differences** – keep SHVDN Enhanced vs Nightly splits in `GunshotWound2/Compat/` (`ShvdnCompat.Enhanced.cs` /
   `ShvdnCompat.Nightly.cs`, included by `$(ShvdnTarget)`). Gameplay code should call `ShvdnCompat`, not use
   `#if SHVDN_*`.

Override variant without changing solution configuration:

```text
msbuild GunshotWound2\GunshotWound2.csproj /p:ShvdnTarget=Enhanced
```

### Deploy to game folder (iteration)

After a successful **GunshotWound2** build, MSBuild copies `$(TargetDir)` to `<game>\scripts\GSW2\` when a local GTA path is configured.
Shared libraries (`LemonUI.SHVDN3.dll`) are copied to `<game>\scripts\` instead (see `Build/Deploy.targets`).

1. Copy `Build/Deploy.props.user.example` → `Build/Deploy.props.user` and set `GtaGameDir_Enhanced` / `GtaGameDir_Nightly`.
2. Alternatively set env vars `GSW2_GTA_DIR_ENHANCED`, `GSW2_GTA_DIR_NIGHTLY`, or `GSW2_GTA_DIR`.
3. If no path is set or the folder does not exist, deploy is **skipped** (build still succeeds).
4. Disable for one build: `/p:DisableGameDeploy=true`.

### OpenIV installer (Release only)

After **Release** / **Release_Nightly** build, MSBuild target **`PackOiv`** (`Build/Installer.targets`, after
`StripReleaseShipArtifacts`) runs `tools/pack-oiv.ps1`: it writes
`Installer\<Enhanced|Nightly>\GunshotWound2_<Enhanced|Nightly>.oiv` straight from `bin\…` plus restored
`.shvdn\<Target>\<Tag>\` (same ship exclusions as Release: no PDB / `WeightedRandomizer.xml` / `LemonUI.SHVDN3.xml`;
`LemonUI.SHVDN3.dll` is installed to `scripts\`). Paths inside the zip use a virtual `content\` tree; nothing is copied
to `Installer\...\content\` on disk. `assembly.xml` in git still lists `source` paths relative to **content** (OpenIV
2.1). OpenIV Package Manager is optional.

Re-pack only (needs a fresh `bin\…` output): `msbuild GunshotWound2\GunshotWound2.csproj /p:Configuration=Release /t:PackOiv`.

| Configuration   | Installer folder      | `.oiv` output |
|----------------|------------------------|---------------|
| Release        | `Installer/Enhanced/`  | `GunshotWound2_Enhanced.oiv` |
| Release_Nightly | `Installer/Nightly/`  | `GunshotWound2_Nightly.oiv` |

### Project overview

- **Script entry point & ECS world**
  - `GunshotWound2.GunshotWound2` is the ScriptHookVDotNet entry point. It:
    - Creates a single Morpeh `World` and a shared `SystemsGroup` for all gameplay systems.
    - Owns `SharedData`, which aggregates configs, services (`WorldService`, `CameraService`, `PedStateService`, `UIService`, `ModelCheckerService`), logging, input listeners, notifier and per-frame timing.
    - Subscribes to `Tick` / `KeyUp` and drives the ECS loop: `Update` → `LateUpdate` → `CleanupUpdate` every frame.
  - On first usable frame it loads and validates XML configs, loads localization, applies settings (hotkeys, notifications, language), then registers all feature modules.

- **Feature modules (per concern)**
  - Each gameplay area is a `*Feature` static class with a `Create` method that wires concrete systems into the shared `SystemsGroup`:
    - `PedsFeature` – discovery, conversion and lifecycle of NPC peds into ECS entities (`ConvertPedSystem`, `NpcDetectSystem`, `PedMovementSystem`, `RagdollSystem`, etc.).
    - `PlayerFeature` – player-specific systems such as detection, camera, mission tracking, speed tracking, death reporting and contextual help.
    - `HitDetection` – converts GTA damage callbacks into structured hit data (`HitDetectSystem`, `WeaponHitSystem`, `MultiBulletHitSystem`, `BodyHitSystem`, `HitCleanSystem`).
    - `WoundFeature` – interprets hit data into wound entities, using configs + `ArmorChecker` and `WoundData`.
    - `TraumaFeature` – long‑term internal damage (`TraumaSystem` and per‑body‑part `*TraumaEffect` classes).
      A trauma is its own entity with `TraumaInfo` plus optional `Bleeding` and `PainGenerator`. `Bleeding.isInternal`
      marks internal bleeding (doesn't heal, can't be bandaged, no FX); when a bleeding heals, `BleedingSystem` removes
      only the `Bleeding` component from a trauma entity, so the trauma itself stays.
    - `HealthFeature` – health, bleeding, self‑healing and blood FX (`HealthChangeSystem`, `BleedingSystem`, `BleedingFxSystem`, `BloodPoolFxSystem`, `SelfHealingSystem`, `TotalHealCheckSystem`).
    - `PainFeature` – pain accumulation and effects (`PainGeneratingSystem`, `AnalgesiaSystem`, `PainChangeSystem`,
      `PainkillersItemEffect` / `PainkillersEffect`). `Pain.amount` is the real pain, `Pain.analgesia` masks it:
      `PerceivedPercent()`/`TooMuchPain()` use the perceived pain `amount * (1 - analgesia)`. `AnalgesiaSystem` runs
      before `PainChangeSystem` and recalculates `analgesia` every frame from its sources (stress analgesia and
      painkillers, combined via `CombineAnalgesia`), it also owns the painkillers lifecycle.
      Wound and trauma pain is added via `Pain.AddInjuryPain`, which also triggers stress analgesia (adrenaline).
    - `StatusFeature` – high‑level ped states (warning / distressed / critical / unconscious) and corresponding visuals.
    - `InventoryFeature` – inventory model and item flow (`Inventory`, `ItemTemplate`, `ItemRegistry`, `AddItemSystem`,
      `InventoryUseSystem`, `UseItemRequest`, `AddItemRequest`), see [Inventory and items](#inventory-and-items).
  - Most systems depend only on `SharedData` and ECS components, which keeps the game-facing GTA API usage localized in services and helpers.

- **Runtime data flow**
  - GTA events (player / ped damage, pickups, movement, etc.) are read via ScriptHookVDotNet and `WorldService`, and mapped to ECS entities:
    - `PedsFeature` and `WorldService` maintain a mapping from GTA `Ped` to ECS entity and a queue of peds to convert.
    - `HitDetection` builds `PedHitData` from raw GTA events.
  - The main pipeline is:
    1. **Hit detection**: Systems in `HitDetection` read GTA damage data into `PedHitData` and related components.
    2. **Wound creation**: `WoundFeature` chooses wound definitions (per body part, weapon, armor) from XML configs and attaches wound / bleeding / trauma requests to the affected ped entity.
    3. **Trauma, health and pain**: `TraumaFeature`, `HealthFeature` and `PainFeature` update components each frame to drain health, start / stop bleeding, accumulate pain and check thresholds for shock, unconsciousness or death.
    4. **Status & behavior**: `StatusFeature`, `PedsFeature` and `PlayerFeature` translate component state into animation changes, movement penalties, ragdoll, visual effects and UI notifications.

- **Config‑driven behavior**
  - All core behaviors are driven by XML configs under `GunshotWound2/Configs` and their `.xml` counterparts at the project root:
    - `BodyPartConfig`, `WeaponConfig`, `ArmorConfig`, `WoundConfig`, `TraumaConfig`, `PedsConfig`, `PlayerConfig`, `InventoryConfig`, `LocaleConfig`, etc.
  - `MainConfig` orchestrates loading / validation and applies global options (difficulty, language, UI policy, pause key, debug settings) to services and systems.
  - This makes wound tables, trauma effects, item availability and ped behavior tunable without recompiling.

- **Services, utils and cross‑cutting concerns**
  - `WorldService`, `PedStateService`, `CameraService`, `UIService`, `ModelCheckerService` hide direct GTA and ScriptHookVDotNet calls behind focused, testable APIs.
  - Utility classes (`GTAHelpers`, `SHVDNHelpers`, `RaycastDebugDrawer`, `MathHelpers`, `RandomExtensions`, `Localization*`, etc.) provide shared helpers for geometry, localization, debugging and logging.
  - `SharedData` is the central dependency carrier; systems receive only what they need via this object plus ECS components, which keeps system constructors thin and consistent.
  - Error handling is centralized in `GunshotWound2.HandleRuntimeException`, with an on‑disk log, on‑screen notifications and optional profiling support (`ProfilerSample`, `GSW_PROFILING`).

- **Input (`Utils/InputListener`)**
    - Single input entry point: keyboard hotkeys (`KeyUp` events) and gamepad hotkeys (`GamepadScheme`: optional
      `Hold` + `Press` GTA controls, polled every frame).
    - Hotkeys are registered into a layer: `InputListener.InputLayer.Gameplay` (default) or
      `InputListener.InputLayer.Menu`.
      The entry point (`ProcessInputOnKeyUp` / `ProcessGamepadInput`) always processes `Menu` and processes `Gameplay`
      only while the mod is not paused.
      `Menu` layer holds `PauseKey`, `MenuKey` and `MenuGamepad`.
  - `Gameplay` hotkeys are ignored while the player can't control the character. `Menu` hotkeys always work, so
    `PauseKey` is available in cutscenes and scripted scenes; `MenuService` itself doesn't open the menu without
    control (`SharedData.PlayerIsInitialized()`). Gamepad hotkeys react only while the gamepad is the active input
    device.
    - Gamepad control checks go through `ShvdnCompat.IsDisabledControl*Pressed` (the `Game.IsControl*Pressed` API is
      obsolete in Nightly).

### Inventory and items

Items are **data from `Configs/Inventory.xml`** (`<Items>`), their behaviour is code selected by `<Effect Type="..."/>`.
The XML format for content creators is described in `CONTENT_README.md`.

- **`ItemTemplate`** (`InventoryFeature/ItemTemplate.cs`) – one item: `key`, `pluralKey`, `progressKey`,
  `useDuration`, three `ItemAnimation`s and `IItemEffect effect`. `InventoryConfig.FillFrom` creates templates with
  `ItemTemplate.FromXml`, `InventoryConfig.Validate` calls `ItemTemplate.Validate` (which calls `IItemEffect.Validate`)
  and checks duplicate keys and loadouts. XML is read **only** in `FromXml` methods (`ItemTemplate`, `ItemAnimation`,
  effects); constructors take ready values.
- **`ItemRegistry`** (`SharedData.itemRegistry`) – dictionary `key → ItemTemplate` (case-insensitive), built in
  `InventoryFeature.Create` from `InventoryConfig.Items`. `InventoryFeature` also registers `GSW_FREE_<KEY>` cheats for
  every item.
- **`Inventory`** component + `InventoryExtensions` – the only place for inventory operations: `AmountOf`/`Has`
  (by template or key), `TryAdd`, `Consume`, `UseItemByKey`. Items are compared by key.
- **Using an item**: `owner.UseItemByKey(sharedData, key, target, instant)` publishes `UseItemRequest`.
  `InventoryUseSystem` owns the whole lifecycle common to all items: owner/target checks, `IsAbleToInteract`,
  `StandStill` of an NPC target, animation choice (self / other / other in ragdoll), progress, vehicle control lock,
  consuming the item (`DontSpendMedicalItemsInEmergencyVehicles`), `GENERIC_THANKS` and notifications.
  `instant: true` skips `OnStart`, the animation and progress and goes straight to finishing (used by the painkillers
  QTE).
- **`IItemEffect`** – only the item-specific part:
    - `Validate(itemName, logger)` – check parameters read from XML.
  - `CanUse(context, out message)` – called on start and on finish (`context.isInProgress`). Must not change state
    or log: the menu calls it on every refresh to disable `ItemPage` buttons. On a failed start
    (`isInProgress: false`) `message` should explain the reason to the player: it's shown both as the error
    notification and as the description of the disabled menu button.
    - `OnStart(context)` – returns the start message.
    - `ApplyEffect(context, out successMessage)` – called after the item is consumed.
- **Item keys used by code** (hotkeys, help tips, QTE, medkit GPS) are in `ItemKeys`. Hotkeys are registered by the
  owning feature (`HealthFeature` – bandages, `PainFeature` – painkillers), not by `InventoryFeature`.

**Adding an item with an existing effect** needs no code: an `<Item>` in `Inventory.xml` + localization rows in
`GunshotWound2.csv`.

**Adding a new effect:**

1. Create `XxxItemEffect : IItemEffect` in the feature it belongs to (e.g. `TraumaFeature` for a splint) with
   `public const string TYPE`, a constructor with parameters, `public static IItemEffect FromXml(XElement node)`
   (missing attributes get `DEFAULT_*` values) and `Validate`.
2. Add `{ XxxItemEffect.TYPE, XxxItemEffect.FromXml }` to `EFFECT_FACTORIES` in `ItemTemplate`.
3. Add the `.cs` file to `GunshotWound2.csproj`, describe `Type` and its parameters in `CONTENT_README.md` and the
   comment in `Inventory.xml`.
4. If the item needs a hotkey: add the key to `ItemKeys` and register the hotkey in the owning feature with
   `UseItemByKey`.

### Menu

The in-game menu is a **utility, not an ECS feature**: it has no systems or components and lives in
`GunshotWound2/Menu/`. Pages are LemonUI menus directly (no own UI abstraction).

- **LemonUI is a hard dependency** of the mod. SHVDN looks for scripts via `Assembly.GetTypes()`, which loads every
  type of the assembly, and the pages derive from `LemonUI.Menus.NativeMenu`, so without `LemonUI.SHVDN3.dll`
  SHVDN can't load `GunshotWound2.dll` at all. Making the menu optional would need a separate assembly loaded by the
  mod itself, so the menu code isn't isolated from the entry point.
- The entry point creates `MenuService` as the last step of the start (after all cheats are registered) inside
  `try/catch`: an initialization error only disables the menu (`menuService == null` + the exception in the log).
  Then it calls `menuService?.Update()` every frame and `menuService?.Dispose()` on cleanup.
- `MenuService` – one LemonUI `ObjectPool` with all pages, registers `MenuKey` / `MenuGamepad` (layer `Menu`) after
  the pages are built. `Update()` closes the menu when the player can't see it (cutscene, lost control, death),
  refreshes the visible page twice per second of real time (`Environment.TickCount`, independent of `Game.TimeScale`)
  and on pause state change, and calls `pool.Process()`. When the pause starts while a page with
  `isAvailableOnPause == false` is shown, the service returns to the main page (muting the closing sound of the
  page). `pool.Process()`, `Toggle()` and the pause handler catch exceptions, log them and close the menu, so the
  menu never stops the mod. The entry point calls `Update()` before
  the paused-ECS block, so the menu works while the mod is paused and requests from menu items are handled in the same
  frame.
- Language change: texts of items are set in constructors of pages, so `MenuService` remembers the language the pages
  were created with (`pagesLanguage`). When `Refresh()` sees that `mainConfig.Language` differs, it closes the menu and
  opens it again; `Open()` recreates all pages in a new `ObjectPool` if the language differs (the old pool is dropped).
  So the player sees the main page in the new language at most 0.5 s after choosing it.
- `MenuPage : NativeMenu` – base class of pages (`Menu/Pages/`). A page passes its subtitle and description (shown on
  its submenu item in the parent page) to the base constructor, creates its items **once** in the constructor
  (`AddButton`, `AddCheckbox`, `AddLabel`, `AddPage` for a submenu) and overrides `Refresh()` to update their
  properties (`Enabled`,
  `Description`, `AltTitle`). `Refresh()` runs on `Opening` and periodically while the page is shown. Don't recreate
  items in `Refresh()` of a visible page: restoring the selection after `Clear()` goes through
  `NativeMenu.SelectedIndex`, whose setter plays a sound. Item actions and `Refresh()` are wrapped in `try/catch` with
  logging.
- Pause: a page passes `availableOnPause: false` to the base constructor if it runs gameplay actions, a single
  gameplay button on an available page (e.g. Helmet on the main page) passes it to `AddButton`. The base class then
  disables such items while the mod is paused (description becomes `MenuUnavailableOnPause`) and restores them
  after, before calling `Refresh()`, so pages don't toggle such items themselves; `Refresh()` checks the protected
  `IsPaused` to skip updating a description that the base class has replaced.
- `AddCheckbox(title, getValue, setValue, description, availableOnPause)` – the base class sets `Checked` from
  `getValue()` on every refresh, so the checkbox stays actual if the value was changed elsewhere. LemonUI raises
  `CheckboxChanged` from the `Checked` setter too, so `setValue` is called only when `Checked` differs from
  `getValue()`, i.e. on a real change by the player.

**Settings page:** `SettingsPage` (available on pause, nothing there goes through ECS) has checkboxes for notification
flags of `MainConfig` (applied via `ApplyTo(notifier)` or read by systems directly) and `UseScreenEffects` (also sets
`cameraService.useScreenEffects`). Every change is saved immediately with `MainConfig.TrySaveSetting(scriptPath,
sectionName, elementName, value, attributeName)`: it loads the XML with `PreserveWhitespace`, replaces one attribute
and saves with `DisableFormatting`, so comments and formatting stay. A failed save is only logged, the value is
already applied in memory. `LanguagePage` lists `LocaleConfig.Languages` (language columns of `GunshotWound2.csv`,
taken from the parsed localization via `Localization.GetLanguages`); choosing one reloads `LocaleConfig` and saves it
with `MainConfig.TrySaveSelectedLanguage`, which also sets `TakeLanguageFromGame` (`TRUE` only for the game
language, see `MainConfig.GetGameLanguage`).

**Adding a page:** derive from `MenuPage` in `Menu/Pages/`, create items in the constructor, update them in
`Refresh()`, add it from a parent page via `AddPage(page)`; pass the description and `availableOnPause: false` (if
the page does gameplay actions) to the base constructor. Localized texts are new `Menu*` keys in `GunshotWound2.csv`
plus fields in `LocaleConfig`.

**Cheats page:** `CheatsPage` is built once in its constructor from `CheatListener.Cheats` (button label = cheat code,
activation via `CheatListener.Activate`), so every cheat registered with `cheatListener.Register(...)` before the menu
is created appears in the menu automatically — in a Debug build including the `#if DEBUG` ones.

**Inventory page:** `InventoryPage` (unavailable on pause) creates one submenu row per template of
`ItemRegistry.Templates`, so the rows are fixed and `Refresh()` only updates them: `Title` is the count via
`ItemTemplate.GetPluralTranslation`, a row with 0 items is disabled, `AltTitle` shows the progress of
`CurrentlyUsingItem` if the player is using this item. Each row opens an `ItemPage` with "use on yourself" and "use on
closest ped" buttons that call `UseItemByKey`, like the hotkeys. `ItemPage` disables a button when there are no items,
the hands are busy (`HandsAreBusy`), there is no closest ped (`MenuNoClosestPed`) or `IItemEffect.CanUse` with
`isInProgress: false` fails for the target (its `message`, or `MenuItemCantUse` if it's empty). The rest of the checks
(`IsAbleToInteract`: standing still, the same vehicle) and the messages stay in `InventoryUseSystem`. A new item in
`Inventory.xml` appears in the menu automatically.

