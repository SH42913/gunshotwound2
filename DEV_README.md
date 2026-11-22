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
    - `HealthFeature` – health, bleeding, self‑healing and blood FX (`HealthChangeSystem`, `BleedingSystem`, `BleedingFxSystem`, `BloodPoolFxSystem`, `SelfHealingSystem`, `TotalHealCheckSystem`).
    - `PainFeature` – pain accumulation and effects (`PainGeneratingSystem`, `PainChangeSystem`, `PainkillersItem` / `PainkillersEffect`).
    - `StatusFeature` – high‑level ped states (warning / distressed / critical / unconscious) and corresponding visuals.
    - `InventoryFeature` – inventory model and item flow (`Inventory`, `ItemTemplate`, `AddItemSystem`, `InventoryUseSystem`, `UseItemRequest`, `AddItemRequest`).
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
    - Hotkeys are ignored while the player can't control the character. Gamepad hotkeys react only while the gamepad is
      the active input device.
    - Gamepad control checks go through `ShvdnCompat.IsDisabledControl*Pressed` (the `Game.IsControl*Pressed` API is
      obsolete in Nightly).

### Menu

The in-game menu is a **utility, not an ECS feature**: it has no systems or components and lives in
`GunshotWound2/Menu/`.
It is split into three layers, so the UI library can be replaced per platform (e.g. a future RagePluginHook build with
RAGENativeUI):

1. **Model** (`Menu/Model/`, namespace `GunshotWound2.Menu.Model`) – plain C#, no GTA / LemonUI types:
    - `IMenuPage` – `Title` + `Build(IMenuBuilder)`. The backend calls `Build` every time the page is shown (opening,
      entering a submenu, going back) and on `Refresh()`, so a page always reads the current game state.
   - `IMenuBuilder` – `AddButton`, `AddSubmenu`, `AddCheckbox`, `AddSeparator`, `AddLabel` (informational item without
     action).
    - `IMenuBackend : IDisposable` – `IsVisible`, `Open`, `Close`, `Refresh`, `Process` (every frame). Implementations
      log errors instead of throwing.
    - `NullMenuBackend` – used when the UI library can't be loaded: the menu never opens, the rest of the mod keeps
      working.
2. **Service and pages** (`Menu/MenuService.cs`, `Menu/Pages/`) – use only the model and domain actions of the mod (
   feature methods, ECS requests).
    - `MenuService(SharedData)` creates the backend via `MenuBackendFactory`, creates the root `MainMenuPage`, registers
      `MenuKey` / `MenuGamepad` (layer `Menu`) and refreshes the visible page when the pause state changes.
    - The entry point only creates the service after configs are loaded, calls `menuService.Update()` every frame (
      before the paused-ECS block, so the menu works while the mod is paused and requests from menu items are handled in
      the same frame) and disposes it on abort.
   - `Update()` closes the menu when the player can't see it (cutscene, lost control, death), rebuilds the visible page
     twice per second (game state may change while it's shown) and processes the backend.
3. **Backend** (`Compat/Menu/`, namespace `GunshotWound2.Compat`) – the only place that references LemonUI:
    - `LemonUiMenuBackend` – standard LemonUI pipeline: one `ObjectPool`, `pool.Process()` every frame, a `NativeMenu`
      per page, pages are (re)built in the `Opening` event, submenus are built lazily.
    - `MenuBackendFactory.LemonUI.cs` – creates the backend in a `[MethodImpl(NoInlining)]` method inside `try/catch`,
      so a missing or incompatible `LemonUI.SHVDN3.dll` falls back to `NullMenuBackend` with an error in the log.
    - Both files are included in `.csproj` only for SHVDN targets (`Condition` on `$(ShvdnTarget)`). The namespace is
      `GunshotWound2.Compat` (not `Compat.Menu`), otherwise `Menu` inside it would resolve to itself.

**Adding a page:** implement `IMenuPage` in `Menu/Pages/`, take `SharedData` (and `MenuService` if needed) in the
constructor, add it from a parent page via `builder.AddSubmenu(page, description)`.
Localized texts are new `Menu*` keys in `GunshotWound2.csv` plus fields in `LocaleConfig`. Disable gameplay actions
while the mod is paused (`sharedData.pauseService.State`).

**Cheats page:** `CheatsPage` is built from `CheatListener.Cheats` (button label = cheat code, activation via
`CheatListener.Activate`), so every cheat registered with `cheatListener.Register(...)` appears in the menu
automatically — in a Debug build including the `#if DEBUG` ones.

**Adding a backend for a new target:** implement `IMenuBackend` in `Compat/Menu/` and provide a `MenuBackendFactory`
with the same `Create(string bannerTitle, ILogger logger)` API, both included in `.csproj` with that target's
`Condition`. Nothing in `Menu/` changes.

