# TTE External Production Spec — 3D Infantry, Drones, Terrain, VFX Textures & 2D Tactical Art

**Document ID:** `TTE-ART-PROD-v1.0`  
**Date:** `2026-12-03`  
**Target Engine:** Unity `6000.6.0f1` — Universal Render Pipeline (URP `17.6.0`, Forward+, Linear Color Space, Metallic Workflow)  
**Purpose:** **Self-contained handoff specification** for external 3D, terrain, VFX-texture, and 2D UI art agents/producers. An external producer needs **only this file** (plus [vehicle_art_spec.md](vehicle_art_spec.md) if producing ground vehicles) to deliver compliant, ready-to-import packages into `E:\Projects\tte-art-staging\<PackageKey>\`.

---

## 0. Delivery Boundary & What Already Exists (Do Not Duplicate)

### 0.1 Delivery Boundary
- **Where you deliver:** `E:\Projects\tte-art-staging\<PackageKey>\` (one PascalCase folder per logical package).
- **Allowed file formats in staging:**
  - 3D meshes & animations: **Binary FBX 7.4+** (`.fbx`) only. *(Do **not** deliver `.glb`/`.gltf`, `.obj`, `.blend`, or Unity `.prefab`/`.mat`/`.asset`/`.meta` files.)*
  - 3D PBR, VFX, & UI textures: **PNG** (`.png`, 8-bit or 16-bit as specified per channel).
  - Heightmaps: **16-bit little-endian raw** (`.raw`) + companion metadata `.json`.
  - Required QA & licence records in every package root: **`DELIVERY.md`**, **`MODEL_SHEET.md`** (for 3D rigs/models), **`PROVENANCE.md`**, and **Cycles/offline proof renders** (`Renders/*.png`).
- **Licence hard gate (`PROVENANCE.md`):** Every source mesh, texture, rig, animation, font, or generator must allow **unrestricted commercial distribution in a compiled game**, modification, and repo storage. Record exact source URLs, licence identifiers (`CC0-1.0`, `CC-BY-4.0`, custom original work, or Owner-approved commercial pack), `aiToolUsed` disclosure, and SHA-256 checksums of all delivered files. **Missing or non-commercial rights = immediate hard rejection.**

### 0.2 Already Staged in `E:\Projects\tte-art-staging` (DO NOT REBUILD)
The following categories are **already completed and staged**—do not recreate them unless given a specific fix request:
1. **67 Ground Vehicles & Recognition Proxies:** Including `T90SBhishma`, `ArjunMk1A`, `ZorawarLT`, `BMP2Sarath`, `NAMICA`, `WhAP8x8`, `KalyaniM4`, `K9Vajra`, `PinakaMBRL`, `Leopard2A5`, `T72B3`, `T72B3M`, `T90M`, `BMP3`, `BTR82A`, `GenericMBT`, `GenericIFV`, `GenericWheeled`.
2. **Modular Environment Kit (`TTEEnvironmentKit01`):** `E01`–`E26` (solid/damaged/window/door/loophole/parapet/rubble walls, small house/shed/warehouse/garage, barriers, fences, sandbags, deciduous trees, bush clusters, rubble piles, generic wreck).
3. **Fortification Props (`Prop_*`):** `Prop_BunkersTrenches`, `Prop_SandbagEmplacements`, `Prop_HescoBarriers`, `Prop_DragonsTeeth`, `Prop_CamoNets`, `Prop_AmmoFuelDepot`, `Prop_RadarDish`.
4. **Regional 4-State Destructible Buildings:** `TTETheater_India`, `TTETheater_MiddleEast`, `TTETheater_Ukraine`, and `TTETheater_HLOD_Wave17`.

---

## 1. Shared Coordinate, Scale & URP PBR Standards

Every 3D asset delivered to TTE MUST obey these exact physical and rendering invariants:

| Property | Mandatory Requirement |
| :--- | :--- |
| **Scale & Units** | `1.0 unit = 1.0 meter` (1:1 real-world dimensions; never stylized/heroic scale). |
| **Coordinate Axes** | After Unity FBX import (`Bake Axis Conversion: Off`): **`+X` Right, `+Y` Up, `+Z` Forward**. |
| **Root Transform** | Position `(0, 0, 0)`, Rotation `(0, 0, 0)` (identity), Scale `(1, 1, 1)` applied before export. |
| **Ground Origin** | Root `(0, 0, 0)` sits at the horizontal center of the footprint with ground contact patches at **`Y = 0.00 m ± 0.01 m`**. |
| **Visual Style** | Grounded, weathered real-world military realism (*WARNO* / *Call to Arms – Gates of Hell* / *Syrian Warfare*). Readable silhouette and surface contrast from **40 m to 350 m** tactical camera altitude; matte military paints (low metallic, realistic dust/edge wear, zero mirror-chrome sheen). |
| **URP Texture Trio** | `<Key>_BaseColor.png` (**sRGB** RGBA8; RGB = albedo calibrated to `45–205` sRGB charcoal-to-sand range, never pure `0` or `255`), `<Key>_Normal.png` (**Linear 16-bit RGB**, **OpenGL `+Y` tangent space**—never DirectX `-Y`), `<Key>_Mask.png` (**Linear RGBA8** Unity URP Lit Mask: **`R` = Metallic, `G` = Ambient Occlusion, `B` = Detail Mask (`0`), `A` = Smoothness**). |
| **Embedded Media** | **Off.** Never embed textures inside `.fbx` files; place all PNGs in `Textures/`. |

---

## 2. Deliverable Group A (`GAP-A1`) — Rigged Infantry, Vehicle Crews & Weapons

Infantry squads in TTE consist of **4–9 individual rigged soldiers** moving, crouching, going prone, snapping to building windows/trenches, and operating rifles, machine guns, and shoulder-fired AT weapons.

### 2.1 Staging Packages to Deliver
Deliver two faction-distinct soldier/crew packages plus one shared tactical handheld weapons package:
1. **`Infantry_ForceA_MountainPlains/`** — Modern Indian/Blue Force infantry & AFV crew kit (modern ballistic helmet, plate carrier/webbing, knee pads, matte olive/mountain-drab battle dress).
2. **`Infantry_ForceB_Opfor/`** — Distinct Opfor mechanized infantry & AFV crew kit (distinct helmet silhouette, chest rig/load-bearing vest, arid-plateau / woodland-digital camo).
3. **`Weapons_InfantryKit01/`** — Shared modular handheld weapon meshes & back-slung tubes attached to soldier sockets at runtime.

### 2.2 Soldier Mesh, LODs & Bone/Socket Contract
Each faction package delivers **2 body variants** (`Soldier_Standard`, `Crewman_AFV`) sharing **one identical Unity Humanoid skeleton** so a single animation set drives every human in the game:

| LOD | Triangle Budget (per soldier, excl. weapon) | Material Slots | Screen-Height Target |
| :--- | ---: | ---: | :--- |
| **`LOD0`** | `2,800 – 4,200 tris` | `1` (`<Key>_Body`, `2048×2048`) | Close camera (`< 50 m`) |
| **`LOD1`** | `1,200 – 1,800 tris` | `1` (shared) | Mid tactical (`50 – 140 m`) |
| **`LOD2`** | `450 – 750 tris` | `1` (shared) | Far tactical (`140 – 350 m`) |
| **`LOD3`** | `160 – 260 tris` (simple rigid silhouette) | `1` (shared) | Strategic zoom (`> 350 m`) |

- **Dimensions:** Standing helmet top = **`1.78 m – 1.84 m`**; boot soles at `Y = 0.00 m`.
- **Skeleton (`Armature`):** Clean **Unity Humanoid-compatible 25–52 bone hierarchy** (`Hips`, `Spine`, `Chest`, `UpperChest`, `Neck`, `Head`, `LeftShoulder/UpperArm/LowerArm/Hand`, `RightShoulder/UpperArm/LowerArm/Hand`, `LeftUpperLeg/LowerLeg/Foot/Toes`, `RightUpperLeg/LowerLeg/Foot/Toes`; max `4` bone weights per vertex; 1-finger mitten thumb+index-group is sufficient—do not spend 30 bones on individual finger phalanges).
- **Mandatory Empty Attachment Sockets** (parented to the listed bone, `+Z` pointing along weapon barrel/forward, `+Y` up):
  - `Socket_Weapon_R` (under `RightHand`) — active held weapon origin (grip trigger-guard pivot).
  - `Socket_Hand_L_IK` (on weapon meshes, see §2.3) — left-hand support grip target.
  - `Socket_Back_Secondary` (under `UpperChest`) — slung AT launcher / stowed rifle when moving or carrying dual kit.
  - `Socket_Headgear` (under `Head`) — optional role kit (nvg/comms headset/officer beret).

### 2.3 Modular Handheld Weapons (`Weapons_InfantryKit01/`)
Static rigid FBX meshes (`LOD0` ≤ `900 tris`, `LOD1` ≤ `350 tris`, `LOD2` ≤ `120 tris`), packed onto **one shared `2048×2048` texture atlas** (`WeaponsKit01_{BaseColor,Normal,Mask}.png`), origin `(0,0,0)` at the **right-hand pistol-grip point**, barrel pointing **`+Z`**, with child empties **`Socket_Muzzle`** (`+Z` forward along bore) and **`Socket_Backblast`** (`-Z` rear of AT tubes):
1. `Wpn_AssaultRifle_A` & `Wpn_AssaultRifle_B` (modern 5.56/7.62 service rifles)
2. `Wpn_SquadLMG` (bipod light/general-purpose machine gun)
3. `Wpn_MarksmanDMR` (scoped designated marksman / sniper rifle)
4. `Wpn_Launcher_RPG` (reusable shoulder-fired anti-tank rocket launcher + warhead)
5. `Wpn_Launcher_ATGM_Portable` (man-portable shoulder/tripod ATGM tube, e.g., Spike/Javelin/Konkurs silhouette + deployed low tripod mesh `Wpn_Tripod_ATGM`)
6. `Wpn_Mortar_81mm` (deployed bipod + tube + baseplate mesh for on-map mortar teams)

### 2.4 Shared Humanoid Animation Set (`Animations_InfantryCore01/`)
Deliver as clean, bone-only FBX clips (`60 fps` or `30 fps`, **In-Place / zero XZ root translation** because authoritative simulation drives world position and yaw, loop pose-matched to `< 0.002 m` / `< 0.2°` error on looping clips):

| Clip File Name | Loop? | Duration | Tactical Purpose |
| :--- | :---: | :---: | :--- |
| `Anim_Inf_Idle_Stand_Rifle.fbx` | Yes | `2.0–3.0 s` | Ready standing alert posture |
| `Anim_Inf_Idle_Crouch_Rifle.fbx` | Yes | `2.0–3.0 s` | Cover / trench / window crouch posture |
| `Anim_Inf_Idle_Prone_Rifle.fbx` | Yes | `2.5–3.5 s` | Pinned / high-suppression prone posture |
| `Anim_Inf_Move_Jog_Rifle.fbx` | Yes | `0.7–0.9 s` | Standard tactical advance (`~3.8–4.5 m/s`) |
| `Anim_Inf_Move_Sprint_Rifle.fbx` | Yes | `0.55–0.7 s` | Fast dash between cover |
| `Anim_Inf_Move_CrouchWalk_Rifle.fbx` | Yes | `0.9–1.1 s` | Careful / suppressed low movement |
| `Anim_Inf_Move_Crawl_Prone.fbx` | Yes | `1.2–1.5 s` | Prone crawl under heavy fire |
| `Anim_Inf_Aim_Stand_Rifle.fbx` | Yes | `1.0 s` | Aimed rifle/LMG stance (additive recoil compatible) |
| `Anim_Inf_Aim_Crouch_Rifle.fbx` | Yes | `1.0 s` | Aimed crouch over wall / window sill |
| `Anim_Inf_Aim_Prone_Rifle.fbx` | Yes | `1.0 s` | Aimed prone firing |
| `Anim_Inf_Fire_Recoil_Additive.fbx` | No | `0.15–0.25 s` | Crisp shoulder kick layered on Aim poses |
| `Anim_Inf_Reload_Crouch_Rifle.fbx` | No | `2.0–2.5 s` | Magazine swap |
| `Anim_Inf_Aim_Crouch_Launcher.fbx` | Yes | `1.0 s` | Shoulder-fired RPG/ATGM kneel aim |
| `Anim_Inf_Reload_Launcher.fbx` | No | `3.0–3.5 s` | Shoulder tube reload |
| `Anim_Inf_Throw_Grenade.fbx` | No | `1.1–1.4 s` | Smoke / frag grenade throw |
| `Anim_Inf_Casualty_Collapse_A.fbx` | No (hold last frame) | `0.9–1.3 s` | Forward/side casualty drop ending flat on `Y = 0` |
| `Anim_Inf_Casualty_Collapse_B.fbx` | No (hold last frame) | `0.9–1.3 s` | Backward/crouch casualty drop ending flat on `Y = 0` |
| `Anim_Inf_Wounded_GroundLoop.fbx` | Yes | `3.0 s` | Serious-wounded low movement on ground |

---

## 3. Deliverable Group B (`GAP-A2`) — Tactical Recon UAV & FPV Loitering Drones

Package key: **`Drones_TacticalPack01/`** (replaces all placeholder cube-stick UAV visuals).

| Asset Key | Real-World Archetype | Dimensions (`L × W × H`) | Hierarchy & Sockets | Budgets (`LOD0 / LOD1 / LOD2`) |
| :--- | :--- | :--- | :--- | :--- |
| **`UAV_Recon_FixedWing`** | Twin-boom tactical ISR UAV (Searcher / Orlan / Heron-lite class) | `~2.4 m × 3.8 m × 0.55 m` | Root → `Fuselage`, `Propeller_Pivot` (`+Z` spin axis), `Gimbal_Camera_Pivot` (`Socket_Sensor`), `Wreck` mesh | `1,800 / 800 / 280 tris`, `1024×1024` PBR |
| **`UAV_Strike_FPVQuad`** | 7–10 inch tactical FPV strike quadcopter with under-slung PG-7V / HEAT warhead | `~0.55 m × 0.55 m × 0.24 m` *(authored at 1:1; presentation may apply optional `1.35×` readability scale)* | Root → `Frame_Warhead`, `Rotor_FL`, `Rotor_FR`, `Rotor_RL`, `Rotor_RR` (`+Y` spin axes) | `1,200 / 480 / 160 tris`, `1024×1024` PBR |

- Origin `(0, 0, 0)` at center of mass (`Y = 0` at belly/skid bottom when parked).

---

## 4. Deliverable Group C (`GAP-A4`) — Flagship `2.0 km × 2.0 km` Terrain & PBR Surface Layers

Package key: **`Map_VS01_FrontierSector/`** (powers the 30-minute Combined-Arms Vertical Slice).

### 4.1 Heightmap & Tactical Relief Requirements
- **Dimensions:** `2,000 m × 2,000 m` (`ScaleFactor = 1.0`).
- **Heightmap File:** `VS01_Heightmap_2049.raw` — **`2049 × 2049` samples**, 16-bit unsigned little-endian (`uint16`), row `0` = South (`Z = 0`), column `0` = West (`X = 0`), accompanied by `VS01_TerrainMeta.json` (`minElevationMeters: 0.0`, `maxElevationMeters: 140.0`).
- **Tactical Relief Layout (Designed for 1:1 Sightline Control per `B49`/`B53`):**
  1. **Southern Approach & Blue Assembly (`Z = 0..450 m`):** Gently rolling agricultural/scrub plains (`0–18 m` elevation) with reverse-slope defilade pockets, tree-lined tracks, and two covered deployment zones.
  2. **Central Canal / Dry Wadi Obstacle (`Z = 750..950 m`):** Sunken cut (`-4 m` below banks) crossed by `1` primary highway bridge site (sized for `IND_Punjab_DCB_Canal_Bridge`), `1` secondary shallow ford, and bank berms offering hull-down tank positions.
  3. **Fortified Village / Compound Crossroads (`X = 850..1300 m, Z = 1050..1400 m`):** Flattened building pads (`slope < 2°` across `20–40 m` lots) ready for `TTETheater_India` houses/shophouses/kiln, surrounded by orchard/forest concealment belts (`150–350 m` sightlines).
  4. **Northern Overwatch Escarpment & Sangar Ridge (`Z = 1450..2000 m`):** Stepped high ground (`+35 m to +85 m`) with navigable switchback tracks (`grade ≤ 18°` for wheeled, `≤ 28°` for tracked) and cliff/scree faces (`> 38°` impassable).

### 4.2 Control Splatmaps & 5 Tileable PBR Terrain Layers (`TerrainLayers_Frontier01/`)
- **Splat Control Masks:** `VS01_Splat0.png` (RGBA8 Linear `2048×2048`: `R = ScrubGrass`, `G = DryDirtTrack`, `B = AsphaltRoad`, `A = RockyScree`) + `VS01_Splat1.png` (`R = CanalMudSand`, `G/B/A = 0`; weights per pixel sum to `1.0 ± 0.01`).
- **5 Seamless Tileable Terrain Material Sets** (`2048×2048`, world tiling `6 m – 12 m`, zero visible macro-repetition grid at `150 m` camera height; each delivering `_{BaseColor,Normal,Mask}.png`):
  1. `TL_Frontier_ScrubGrass`
  2. `TL_Frontier_DirtTrack`
  3. `TL_Frontier_AsphaltWeathered`
  4. `TL_Frontier_RockyScree`
  5. `TL_Frontier_RiverbedSandMud`

---

## 5. Deliverable Group D — URP Combat VFX Flipbooks & DBuffer Decal Atlases

Package key: **`VFX_CombatTextures01/`** (eliminates hard-edged procedural circles and flat particle quads).

1. **Particle Flipbooks (`2048×2048`, `8×8` = 64 frames, premultiplied/straight alpha PNG + optional motion/normal sheet):**
   - `VFX_Explosion_FireballDust_8x8.png` — grounded high-explosive dirt/debris/brief-flash burst (85% dust/smoke, 15% hot core—not sci-fi neon).
   - `VFX_Smoke_PlumeLoop_8x8.png` — billowing dark oil smoke (burning tank wreck) & white-grey screening smoke (phosphorus/hexachloroethane grenade), neutral greyscale luminance for tinting.
   - `VFX_MuzzleBlast_ShockDust_4x4.png` (`1024×1024`) — directional propellant flash + lateral muzzle-brake shock dust.
2. **DBuffer Ground & Wall Decal Textures (`1024×1024` `_{BaseColor,Normal,Mask}.png` with soft alpha edge fade):**
   - `Decal_Crater_ShellSmall` (30 mm / mortar `1.5–2.5 m`)
   - `Decal_Crater_ArtilleryLarge` (120–155 mm `4.5–7.0 m` charred rim + ejected soil)
   - `Decal_Scorch_VehicleWreck` (`6.0 m` blackened soot + oil stain under burnt hulks)
   - `Decal_Impact_WallSpall` (`0.8–1.5 m` concrete/brick pockmark & AP penetration hole)
   - `Decal_TrackMark_Strip` & `Decal_TireMark_Strip` (tileable ribbon strip)

---

## 6. Deliverable Group E — 2D Tactical Icons, Silhouettes & HUD Cursors

Package key: **`UI_TacticalSymbology01/`** (all crisp clean-alpha PNGs + master `.svg` sources so UI Toolkit scales cleanly from `1080p` to `4K`).

1. **NATO / WARNO-Inspired Unit Class Badges (`128×128` white monochrome alpha PNGs — tinted by affiliation in UI Toolkit):**
   - `Icon_Class_MBT`, `Icon_Class_LightTank`, `Icon_Class_IFV`, `Icon_Class_APC_Wheeled`, `Icon_Class_Recon`, `Icon_Class_InfantryRifle`, `Icon_Class_InfantryATGM`, `Icon_Class_Mortar`, `Icon_Class_ArtillerySPG`, `Icon_Class_SHORAD`, `Icon_Class_UAV_Recon`, `Icon_Class_UAV_FPV`, `Icon_Class_Logistics`, `Icon_Contact_Unknown`.
2. **Unit Card Side-Profile Silhouettes (`512×192` monochrome crisp silhouettes):**
   - Clean side-profile vector silhouettes for each vertical-slice vehicle & squad class (`T90SBhishma`, `ArjunMk1A`, `BMP2Sarath`, `WhAP8x8`, `NAMICA`, `K9Vajra`, `T72B3M`, `BMP3`, `BTR82A`, `InfantrySquad`, `ReconUAV`).
3. **Module, Posture & Morale Micro-Icons (`64×64` PNGs):**
   - Modules: `Mod_Tracks`, `Mod_Wheels`, `Mod_Engine`, `Mod_TurretDrive`, `Mod_Optics`, `Mod_AmmoRack`, `Mod_Crew`, `Mod_ERA`.
   - States: `State_Suppressed`, `State_Pinned`, `State_Broken`, `State_Garrisoned`, `State_CoverLight`, `State_CoverHeavy`, `State_RadioLinkLost`, `State_SmokeReady`.
4. **Hardware Cursors (`64×64` RGBA8 PNGs with hotspot coordinates in `DELIVERY.md`):**
   - `Cursor_DefaultSelect`, `Cursor_MoveOrder`, `Cursor_ReverseMove`, `Cursor_AttackTarget`, `Cursor_AttackBlocked`, `Cursor_GarrisonEnter`, `Cursor_EmbarkVehicle`, `Cursor_ArtilleryCall`, `Cursor_LosInspect`.

---

## 7. Pre-Delivery Verification Checklist (Producer Must Run Before Handing Off)

Every delivered folder `E:\Projects\tte-art-staging\<PackageKey>\` MUST pass all 8 checks:
1. `PROVENANCE.md` present with commercial-safe licence proof and exact SHA-256 hashes of every file.
2. `DELIVERY.md` & `MODEL_SHEET.md` present with triangle counts per LOD, texture dimensions, bone/socket names, and hotspot/elevation metadata.
3. Re-import every `.fbx` into a clean scene: root `(0,0,0)`, rotation `(0,0,0)`, scale `(1,1,1)`, `+Z` forward, `+Y` up, ground contact `Y = 0 ± 0.01 m`, zero embedded textures.
4. Humanoid rigs pass Unity Humanoid Avatar mapping with 0 bone-axis errors; all named `Socket_*` empties present with `+Z` along functional direction.
5. Looping `.fbx` animations match first/last frame pose seamlessly with zero XZ root drift.
6. All `_Normal.png` maps verified **OpenGL `+Y`** (green channel lit from top) and `16-bit`; all `_Mask.png` maps verified `R=Metallic, G=AO, B=0, A=Smoothness`.
7. Offline proof renders (`Renders/*_Turntable.png` + `*_150m_Tactical.png`) included.
8. Zero `.blend`, `.glb`, `.prefab`, `.mat`, `.asset`, or `.meta` files inside the delivery folder.
