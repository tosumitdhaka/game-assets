# Vehicle art specification

**Status:** Proposed (designer, 2026-11-18).
- The phase architect answered the contract questions as interim rulings A1–A6: cross-phase item 16 in `docs/implementation/plan_v2/G03a_architect_rulings_register.md`, PR 114. The chief architect may re-rule them. They are folded in below and cited as [A1]–[A6].
- Items marked **[OWNER]** wait for an owner decision.
- The other rules apply to every vehicle model that enters TTE.

**Applies to:** every ground-vehicle model bound through `ViewBinding` (D1 §5.6), whatever its source: Blender, Asset Store, a bought pack, or a procedural or AI-assisted generator.

**Family specs (2026-11-19).** The production side works from [vehicle_families/common.md](vehicle_families/common.md) (the shared rules), one family spec per family ([MBT](vehicle_families/mbt.md), [tracked IFV/APC](vehicle_families/tracked_ifv_apc.md), [wheeled APC/IFV](vehicle_families/wheeled_apc_ifv.md), [not yet needed](vehicle_families/not_yet_needed.md)) and a per-model [sheet](vehicle_families/model_sheet_template.md). They restate this spec's rules for producers and add the family-specific parts (troop exits, wheeled steering, ATGM launchers). This spec keeps the rationale, the published-field map (§3), the contract requests (§11) and the final acceptance (§10). **Precedence:** the family specs govern their family-specific items (hierarchy, troop exits, pitch-proof range, the running-gear damage form, dimension targets and ranges, budgets, silhouette features); this spec wins on the shared rules. Report any conflict to the designer.

**Does not cover:** infantry, aircraft, drones, buildings or effects art. Those get their own specs.

**Authority:**
- v4 and D1–D8 own the simulation. This spec adds no simulation state.
- Every visual below maps to a field the presentation extract publishes today (§3). A visual that would need a new field is listed in §11 as a contract request. It is not part of this spec.
- Art style comes from delivery plan §7.2: "readable, semi-realistic, low-to-mid poly". Readability (force colours, silhouettes, damage states) beats detail.

---

## 1. Why the rules exist (tactical purpose)

Art matters to the player in four ways:
1. **Silhouette and class:** the player can tell MBT from IFV, and T-72 from Leopard, at a tactical camera distance of 50–400 m.
2. **Facing and aim:** the player sees where an own vehicle's hull and gun point. This is the basis of the directional-armour play (v4 §9.3).
3. **Capability loss:** the player sees immobilised, burning and knocked-out vehicles without opening the unit card (D7 §3.1 shows the details).
4. **Agreement with the simulation:**
   - a hull-down tank must look hull-down;
   - a wreck must sit where its cover is;
   - a gun must point where the simulation aims it.

   When art and simulation disagree, the player loses trust in the simulation.

Anything that serves none of these four is optional detail and must fit the budgets in §7.

---

## 2. Units, axes and origin

| Rule | Value |
|---|---|
| Unit | 1 unit = 1 metre. Real-world dimensions, not stylised scale |
| Up | Unity +Y |
| Forward | Unity +Z, the hull front (driver side forward) |
| Right | Unity +X |
| Root transform | position (0,0,0), rotation identity, scale (1,1,1) after import. No scale or rotation is compensated in a prefab |
| Origin | On the ground plane, under the hull footprint centre. The track or wheel contact patches touch y = 0 |

**Why the origin sits at ground contact:** the simulation sets the body's y to the bilinear terrain height at the hull centre. A least-squares plane through the 5 footprint samples sets pitch and roll (spec G03a item 2). The pose position is a ground point, so a model whose tracks float 0.2 m above its origin floats 0.2 m above the terrain.

**Tolerance:** contact patches at y = 0 ± 0.02 m. Road wheels at rest load, with no suspension droop modelled.

### 2.1 Agreement with the chassis data

The chassis definition carries register rows used for movement and line of sight. Today these are the generic MBT rows: `plc.chassis.mbt.hull_half_length` 3.6 m, `hull_half_width` 1.8 m, and `sample_height_0/1/2` 0.5, 1.5 and 2.3 m. B06 will add per-vehicle rows. The model must agree with the chassis it is bound to:

| Model measure | Matches | Tolerance |
|---|---|---|
| Hull length, without gun overhang, cage or stowage | 2 × `hull_half_length` | ±10% |
| Hull width over tracks or skirts | 2 × `hull_half_width` | ±10% |
| Turret roof height (top of turret armour, not antennas or sights) | highest `sample_height_n` | ±0.25 m |

Measure from the named hull and turret parts only (§4). A whole-model bounding box includes the barrel, antennas and cage, so it does not compare.

**Why:**
- Sight and exposure use these sample heights, and aim goes to them (spec G03a items 37 and 39).
- Suppose a model is 2.8 m tall while its top sample is 2.3 m. The player sees the turret above a crest while the simulation counts the tank as fully hidden.
- This rule keeps hull-down play legible.

**The data is authoritative [A4].** A mismatch is fixed in the art, or raised as a B06 data question with evidence (for example, published dimensions for that vehicle). The data is never changed to fit the art. The tolerance rule is accepted as written above [A4].

### 2.2 Turret and gun sign convention

These signs come from the current simulation code: `WeaponSimulation.cs` aim and `SimulationSession.Presentation.cs` copy-out.

- `OwnEntityView.TurretYaw` is in radians, relative to the hull forward. It is `atan2(x, z)` in hull space, so positive yaw turns the gun from +Z towards +X (clockwise seen from above).
  - Unity's positive rotation about +Y does the same, so the presentation sets `Turret_Pivot.localRotation = Euler(0, yaw°, 0)`.
- `OwnEntityView.TurretPitch` is in radians, and positive means elevation (`atan2(height, distance)`).
  - Unity's positive rotation about +X tips +Z downwards, so the presentation sets `Gun_Elevation_Pivot.localRotation = Euler(−pitch°, 0, 0)`.
- At rest, both pivots have identity local rotation. The gun points along +Z, level with the hull deck.

The model must make these formulas correct with no per-model offsets. The phase architect confirmed this convention [A3].

---

## 3. What the simulation publishes, and what art may show

The presentation extract publishes own vehicles and other forces' vehicles differently (D2 §6/§8, D7 §1, `PresentationViews.cs`). **Art never shows what the viewer's force does not know.**

### 3.1 Own vehicles (`OwnEntityView`)

| Published field | Visual it drives |
|---|---|
| `Pose` (previous and current, interpolated) | root position and rotation |
| `Speed` | track UV scroll, wheel spin, exhaust intensity |
| `TurretYaw`, `TurretPitch` | `Turret_Pivot`, `Gun_Elevation_Pivot` (§2.2) |
| `ModuleConditions` / `ModuleHealthPercent` for Engine, Tracks, TurretMechanism, Optics, Ammunition, Crew (each Operational, Degraded or Destroyed) | damage visuals (§5) |
| `Capability` (`CanMove` clear = immobilised) | immobilised cue (§6) |
| `IsWreck` | wreck variant (§6) |
| events (`ShotFired`, `Impact`, `VehicleDefeated`…) | muzzle flash at sockets, impact decals, one-shot effects |

### 3.2 Other forces' vehicles (`ContactView` plus world deltas)

A contact carries an estimated position, velocity, uncertainty, `ClassLevel` (Detected, Recognized, Identified), `Affiliation`, `PostureCue` (Active, Casualty, Defeated, Abandoned) and age. It has **no** module conditions, **no** turret yaw or pitch, and **no** hull orientation.

What art may show:
- **Facing carries no truth [A1, refined].** The contact has no heading or turret estimate, so its facing and turret angle never come from world truth.
  - `ContactView.Velocity` is knowledge. When its horizontal speed is above a small threshold, the hull may face along it.
  - Otherwise the model keeps its last displayed facing, or the neutral facing (world +Z) if it has none.
  - The turret stays at rest until C2.
- **Damage:** only what `PostureCue` and world deltas say. That is Defeated or Abandoned, plus smoke, fire and wreck deltas (`WorldDeltaView`). Module damage meshes never appear on a contact.
- **Colour:** force colour follows the published `Affiliation`. An Unknown contact never shows its true faction colour or national markings.
- **Model choice by class level [A1]:**

  | `ClassLevel` | Shows |
  |---|---|
  | Detected | the D7 contact marker |
  | Recognized | the generic class model for its `Classification`. The marker is used until that art exists |
  | Identified | a **representative** model for the identified class (MBT, IFV), bound by faction and class. When the mission does not fix the faction [A8], the generic class model |

  The true variant is never shown: D2's class ladder stops at class, so the variant is world truth. Showing variants waits for a variant-level identification contract. Art consequence: each faction needs one representative MBT and one IFV model, plus faction-neutral generic class models per Classification (`GenericMBT`, `GenericIFV`, `GenericWheeled` staged in `E:\Projects\tte-art-staging`). The ViewBinding maps these by faction and class, separately from the own-vehicle variant binding (rulings A7–A9; active roster in [VERTICAL_SLICE_PLAN.md](../../VERTICAL_SLICE_PLAN.md)).

---

## 4. Hierarchy and naming

Names are exact, case-sensitive and ASCII. Presentation code finds parts by name, so a renamed node breaks binding. `_L` is the vehicle's left and `_R` its right, seen from the driver's seat (−X and +X).

D1 §5.2 composes a vehicle from **Chassis + WeaponStation + Kits**, and D1 §5.6 binds each part to its own model. So a vehicle is delivered as **separate bindable models**: a chassis model, a station model, and one model per kit. Variants (for example an ERA kit or a cope cage) attach to sockets. They are never baked into the chassis or turret mesh, and never shipped as a whole duplicate model.

### 4.1 Chassis model

```text
<VehicleKey>_Chassis                    root, at ground origin (§2)
├── Hull                                hull armour shell (one mesh or a few; may be merged at LOD1+)
├── Hull_EngineDeck                     separate mesh: engine deck and grilles (§5)
├── Hull_Details                        lights, tow hooks, tools, stowage (merge-friendly)
├── Hatch_Driver                        mesh, pivot on the hinge axis, local +X = hinge axis (§4.4)
├── Running_L                           left running gear group
│   ├── RoadWheel_L_01 … _NN            one mesh per wheel, pivot at the wheel centre, spins about local X
│   ├── Idler_L                         pivot at the centre
│   ├── Sprocket_L                      pivot at the centre
│   └── Track_L                         continuous track belt, UV laid along the belt for scrolling (§8.3)
├── Running_R                           mirror of Running_L
├── Socket_TurretRing                   where the station model attaches (§4.3)
├── Socket_*                            chassis sockets (§4.3)
└── Damage_*                            damage meshes, disabled by default (§5)
```

- Wheeled vehicles use `Wheel_L_01 … _NN` and `Wheel_R_01 … _NN`, numbered by axle. A steered wheel sits under its own `Steer_<side>_<NN>` pivot (yaw about local Y) so it can steer and spin; see [the wheeled family spec](vehicle_families/wheeled_apc_ifv.md) §1.
- Return rollers are optional (`Roller_L_01 …`). They may be merged into `Running_L` at any LOD.
- Numbering starts at the front: `_01` is the front-most wheel.

### 4.2 Station (turret) model

```text
<VehicleKey>_Station                    root = Turret_Pivot
└── Turret_Pivot                        pivot on the turret ring centre, at ring height; rotates about local Y only
    ├── Turret                          turret armour shell
    ├── Turret_Ring                     separate mesh: ring and race (§5)
    ├── Turret_Optics                   separate mesh: gunner and commander sights, periscope heads (§5)
    ├── Turret_Details                  stowage, antennas, rails (merge-friendly)
    ├── Hatch_Commander, Hatch_Gunner   hinged meshes (§4.4)
    ├── Socket_*                        station sockets (§4.3)
    └── Gun_Elevation_Pivot             pivot on the trunnion axis (the breech end, not the muzzle); rotates about local X only
        ├── Gun_Mantlet
        ├── Gun_Barrel
        └── Socket_Muzzle_Main, Socket_Muzzle_Coax
```

- The station root sits exactly on the chassis `Socket_TurretRing` when bound. With identity rotation, its +Z matches hull +Z.
- An RWS or pintle mount uses the same pattern with its own `Turret_Pivot` and `Gun_Elevation_Pivot`. A vehicle with two stations (for example a commander's HMG) has two station models. Note that the extract publishes one yaw/pitch pair per entity today (§11).
- Moving parts sit only under the pivot that moves them. No turret mesh is parented to the hull, and no gun mesh to the turret root.

### 4.3 Sockets

Sockets are empty transforms (no mesh). The socket's +Z points along the effect's direction (out of the barrel, out of the exhaust), and +Y is up.

| Socket | Parent | Purpose | Required |
|---|---|---|---|
| `Socket_TurretRing` | chassis | station attach point | yes, if the vehicle has a turret |
| `Socket_Muzzle_Main` | `Gun_Elevation_Pivot` | main gun flash and tracer start, at the muzzle face | yes, if armed |
| `Socket_Muzzle_Coax` | `Gun_Elevation_Pivot` | coax MG flash | if fitted |
| `Socket_Muzzle_RoofMG` | the roof MG's own pivot (or `Turret_Pivot` if fixed) | roof MG flash | if fitted |
| `Socket_Sight_Gunner`, `Socket_Sight_Commander` | `Turret_Pivot` | sight glint and future sight-camera views; at the sight's aperture | yes |
| `Socket_Sight_Driver` | chassis | driver periscope | yes |
| `Socket_Smoke_L_01 …`, `Socket_Smoke_R_01 …` | `Turret_Pivot` (or chassis if hull-mounted) | smoke grenade launch, one per tube, +Z along the tube | if fitted |
| `Socket_Exhaust_01 …` | chassis | exhaust and engine smoke | yes |
| `Socket_FX_Engine` | chassis | engine fire and smoke (§5) | yes |
| `Socket_FX_Ammo` | chassis, above the main ammunition stowage | cook-off jet and fire (§5) | yes |
| `Socket_FX_Hull` | chassis, hull centre at deck height | generic burning or wreck fire | yes |
| `Socket_Crew_Commander`, `Socket_Crew_Gunner`, `Socket_Crew_Driver` | the hatch's parent | hatch-out figure position and bail-out spawn hint (D7 §1 discontinuities) | yes |
| `Socket_Kit_<Name>` | chassis or `Turret_Pivot` | kit attach point (for example `Socket_Kit_CopeCage`, `Socket_Kit_ERA_Hull`) | per kit the variant may carry |

**Sockets are visual only.**
- Projectile origin, sight rays and aim come from the simulation: the body pose plus the authored mount and sight data.
- The presentation starts the muzzle flash and the first tracer segment at `Socket_Muzzle_Main`, and blends the tracer to the published projectile position.
- A socket that sits more than 0.5 m from the simulation's mount position shows up as a visible tracer kink. Report it as a data mismatch to fix in the chassis or station data, not in the art.

### 4.4 Hatches

Hatches are separate meshes with a pivot on the hinge, closed at rest. The simulation designs a per-seat Open/Closed buttoned state (D6 §6), but the extract does not publish it yet (§11). Hatches are therefore **prepared but not driven**: they stay closed until a contract publishes the state.

### 4.5 Kits

A kit model has its own root, placed by matching its `Socket_Kit_<Name>` on the chassis or station. Kit meshes follow the same LOD and material rules (§7, §8).
- A cope cage on the turret is a child of `Turret_Pivot`, so it turns with the turret.
- Slat or ERA on the hull is a child of the chassis.

---

## 5. Damage meshes

**Purpose:** show the capability losses the simulation already tracks (Phase 08 modules, D6 §6). The simulation publishes six module types for own vehicles: Engine, Tracks, TurretMechanism, Optics, Ammunition and Crew. Each is Operational, Degraded or Destroyed, with a health percentage.

| Module (published) | Separate mesh | Degraded | Destroyed | Required |
|---|---|---|---|---|
| Engine | `Hull_EngineDeck` | light smoke at `Socket_FX_Engine` (effect only) | `Damage_EngineDeck`: scorched or blown grille mesh plus heavy smoke; fire comes from the Fire world delta | yes |
| Tracks | `Track_L`, `Track_R` and wheels | none | `Damage_Track_L` and `Damage_Track_R`: thrown or broken track (a broken belt lying behind the sprocket, with the run partly missing). Wheeled: per the wheeled family spec §4 | yes, both sides |
| Optics | `Turret_Optics` | none | `Damage_Optics`: smashed sight heads (cracked glass material, bent cover) | yes |
| TurretMechanism | `Turret_Ring` | none | no mesh swap required. The turret stops turning because the simulation stops yaw. An optional ring-scorch decal is allowed | mesh separate; variant optional |
| Ammunition | none (internal) | none | the cook-off sequence plays at `Socket_FX_Ammo`, then the vehicle goes to Wreck (D6 §6) | socket only |
| Crew | none | none | no art. Crew state is a unit-card item | none |

**Rules:**
- A damage mesh is a sibling of the intact part under the same parent, disabled by default. The presentation swaps the intact mesh for it, and never blends shapes.
- Damage meshes exist at LOD0 and LOD1. At LOD2, a material swap (scorched) is enough. At LOD3, there is none.
- **One Tracks module:** the simulation has one Tracks module, not one per side. The art provides both sides. Until a per-side contract exists (§11), the presentation chooses the side, a cosmetic rule owned by the presentation spec. A suggested rule: the side of the latest own impact, else left.
- Damage visuals never change the silhouette in a way that suggests a capability the simulation does not have. For example, a "blown-off gun" mesh would imply loss of fire that the simulation may not model.

---

## 6. Vehicle states

| State | Source field | Visual |
|---|---|---|
| Intact | default | LOD set |
| Damaged | any module Degraded or Destroyed | §5 swaps and effects |
| Immobilised | `CanMove` clear in `Capability` | the Tracks or Engine damage visuals that caused it; no extra mesh. The unit card shows the reason |
| Defeated, not wrecked (crew out or dead) | `Defeated` on the unit; `PostureCue` Defeated for contacts | no mesh change. Presentation cue only (for example a desaturated outline). Hatches cannot open until §4.4 is driven |
| Abandoned | `PostureCue` Abandoned (contacts); lifecycle (v4 §3.2) | no mesh change |
| Wreck | `IsWreck` (own); `WorldDeltaView` Wreck (all viewers) | `<VehicleKey>_Wreck` variant (below) |

### 6.1 Wreck variant (required)

- **Built from the same chassis and station geometry:** a burnt material set (charred albedo, high roughness, no emissive), with the tracks sagging or broken on both sides, and optics and details removed or blackened.
- **Turret on, at rest yaw.** The simulation does not tell a catastrophic explosion from a burn-out (v4 §9.4), and it does not publish the turret angle at death. One wreck variant therefore serves every death.
- **Optional:** a turret-blown-off variant. It may be authored now, but it is not shown until a contract selects it (§11).
- **Same footprint and height as the intact chassis (§2.1).** The simulation uses wreck hull plates as cover (D6 §5), so the wreck must stand where the cover is.
- **LOD and collision:** LOD0 and LOD2 are enough. The wreck reuses the vehicle's collision proxy (§7.2).

---

## 7. LOD and collision

### 7.1 Budgets (proposed, unmeasured)

These numbers are **starting budgets**, not measured results. They are checked against the T0/T1 frame budget (v4 §15: 60 fps at T0/T1 with the rendering share of a 16.7 ms frame) when the first model is in a scene (B11 part 3), and revised with evidence.

| LOD | Use (tactical camera) | MBT triangles | IFV/APC triangles | Materials | Textures |
|---|---|---|---|---|---|
| LOD0 | close, < ~60 m or screen height > 25% | ≤ 20,000 | ≤ 16,000 | ≤ 3 | 2048² atlas + 1024² tracks/wheels (§8) |
| LOD1 | ~60–150 m | ≤ 8,000 | ≤ 6,500 | ≤ 2 | same set |
| LOD2 | ~150–400 m | ≤ 3,000 | ≤ 2,500 | 1 | same set, or a 1024² variant |
| LOD3 | > ~400 m, minimap-scale views | ≤ 800 | ≤ 700 | 1 | 512² |
| Wreck LOD0 / LOD2 | as above | ≤ 12,000 / ≤ 2,000 | ≤ 10,000 / ≤ 1,800 | ≤ 2 / 1 | burnt set |
| Kit (each) | follows the host LOD | ≤ 3,000 at LOD0, ≤ 1,000 at LOD1, ≤ 300 at LOD2, none at LOD3 | same | shares the host atlas or 1 | |

Triangle counts are the sum over chassis, station and all fitted kits at that LOD, except the kit row.

**Rules:**
- **Each LOD step must at least halve the triangles from LOD1 down.** LOD0 → LOD1 must cut at least 50%. A LOD1 only 20% below LOD0 (as in one audited prototype) costs memory and gains little.
- **The material count matters as much as triangles.** At the long-term target of about 1,000 active units, draw calls and SRP Batcher compatibility limit before triangles do. One material per part (25–40 materials, as in the generated prototypes) is rejected at every LOD.
- **LOD2 and LOD3 keep the silhouette class:** turret on hull, gun length, the number of road wheels (as a texture or a merged mesh), and any distinctive shape (wedge turret, ERA bricks, rear bustle). That is what tells T-72 from Leopard at range.
- `Turret_Pivot` and `Gun_Elevation_Pivot` exist at **every** LOD, so the gun turns at any distance. Wheel pivots and damage meshes stop at LOD1. Tracks at LOD2 and below are one mesh per side, UV-scrolled.
- LOD transitions use Unity `LODGroup` with cross-fade off by default. Switch distances are set in TTE, not in the source file.

### 7.2 Collision proxy

**The collision proxy is for picking only:** mouse selection, box selection and camera occlusion. **The simulation never reads Unity colliders** [A2]: Runtime and Contracts make no `UnityEngine.Physics` calls.
- Hits, armour zones, sight rays and movement come from simulation data: armour layout (v4 §9.3), chassis footprint and sight geometry.
- A proxy is never used as hit geometry, and no gameplay code may raycast it for outcomes.

The proxy:
- is 1–4 convex boxes or hulls named `Collision_Hull`, `Collision_Turret` (a child of `Turret_Pivot`, so it turns), and optionally `Collision_Front` and `Collision_Rear`;
- is ≤ 200 triangles in total;
- covers the visible silhouette within about 0.2 m, without the barrel or antennas;
- has no renderer and a non-rendered layer.

---

## 8. Materials, textures and pipeline

### 8.1 Materials

- **Shader:** URP Lit (`Universal Render Pipeline/Lit`), metallic workflow. No custom shaders in the source file.
- Track scrolling, force tint and damage swaps are done by TTE material instances and properties. They are added in TTE when the model is bound, not shipped in the source file.
- **Material set per vehicle:**
  1. `<VehicleKey>_Body`: hull, turret, gun and kits, as one atlas;
  2. `<VehicleKey>_Running`: tracks and wheels;
  3. optionally `<VehicleKey>_Glass`, for optics and periscopes.

  The wreck uses `<VehicleKey>_Burnt` (body and running in one).
- **Force colour is never baked into the albedo.** Base camouflage is neutral (a faction's real scheme is fine). Selection, force outline and the Unknown-contact look are presentation overlays (D7 §1).
- **National markings** (flags, tactical numbers) are a separate decal mesh or texture layer: `Marking_*` under the part it sits on. The presentation can hide it for an Unknown contact (§3.2).

### 8.2 Texture set (per material)

| Map | Format | Notes |
|---|---|---|
| Base colour (albedo) | sRGB PNG | no baked lighting, light AO only |
| Normal | linear PNG, **OpenGL (+Y) convention** (Unity's) | DirectX normals must be converted (flip G) before delivery |
| Mask | linear PNG, URP Lit mask: R = metallic, G = occlusion, A = smoothness | smoothness = 1 − roughness. Packed by the pipeline worker |
| Emission | only if needed (lights) | most vehicles have none |

**Sizes:**
- body 2048²;
- running 1024²;
- glass 256²;
- burnt 2048².

A source with 4096² maps is downsized at delivery, not imported at 4K.

### 8.3 Texel density and UVs

- **Target 128–192 px/m on the body atlas at LOD0.** 2048² over an MBT's roughly 120 m² of visible surface, at about 70% packing, gives about 160 px/m. That is plenty at tactical camera range.
- Running gear at ≥ 128 px/m.
- UV channel 0 is the texture layout. Mirrored UVs are allowed for left and right parts.
- **Track UVs:** the belt runs along V, so scrolling is a V offset. One full V repeat equals a whole number of track links.

### 8.4 Export and delivery to TTE

TTE has no glTF importer: `com.unity.cloud.gltfast` is not in `Packages/manifest.json`, and adding a package needs the owner's OK. **Delivery format is FBX** (binary FBX 7.4 or later), with PNG textures beside it.

| Step | Rule |
|---|---|
| Source of truth | a `.blend` or the store's FBX, kept **outside** TTE, under `E:\Projects\military_assets\Tools\AssetSources\<Vehicle>\`. Asset production is the `military_assets` agent's work (owner, 2026-11-18). TTE publishes requirements in `E:\Projects\tte-art-staging\requirements\TTE_asset_requirements.md` and receives deliveries in `E:\Projects\tte-art-staging\<Key>\` |
| Export | from Blender. Apply all transforms (scale 1, rotation 0) before export. The result must meet §2 on import. Export settings are not fixed here: they are proven by the round-trip check |
| Round-trip check | the producer imports into a scratch Unity project, for example `military_assets`, never TTE's shared Unity slot, then confirms: root identity and scale 1; hull front along +Z; tracks on y = 0; `Turret_Pivot` yaw and `Gun_Elevation_Pivot` pitch follow §2.2; sockets point their +Z correctly. Record the check in the delivery note |
| What crosses into TTE | **FBX and PNG only.** Prefabs, materials, LOD groups and `ViewBinding` entries are built inside TTE's editor (6000.6.0f1) |
| Not copied | `.prefab`, `.mat`, `.asset` or `.meta` files from `military_assets`. That project runs 6000.6.7f1, and its serialized assets and GUIDs are not carried over |
| Folder in TTE | `Assets/Content/<Pack>/Art/Vehicles/<VehicleKey>/{Models,Textures,Materials,Prefabs}` [A6]. Art belongs to its content pack (spec G01 §3.6), so a DLC pack carries its own. Core art goes in `Assets/Content/Core/Art/Vehicles/…` |
| Large files | about 1.5–5 MB per FBX and 1–16 MB per texture set. **Owner decision (2026-11-18): TTE adopts Git LFS** for `*.fbx`, `*.png`, `*.tga`, `*.psd` and `*.exr` before the first art set lands. The `.gitattributes` change comes first, ahead of the B11 part 3 binding work |

`<VehicleKey>` is PascalCase ASCII, matching the B06 vehicle (for example `T72B3`, `Leopard2A5`, `BMP2`). It is a file name only. Simulation keys stay in the register's `[a-z0-9._-]` vocabulary.

---

## 9. Provenance and licence register

Every art file that enters TTE needs a record in **`Data/AssetLicenses/<pack>.json`**. This is the only register (B11 architect ruling, 2026-11-18): `core.json` for the Core pack. The schema is `Data/AssetLicenses/asset-licence.schema.json`, and `ci/asset_licence_lint.py` fails the build when a tracked art file has no matching record.

| Field | What to write for a vehicle |
|---|---|
| `asset` | exact path, or a folder ending in `/` that holds **only** that one source's files (for example `Assets/Content/Core/Art/Vehicles/Leopard2A5/`). A folder record is allowed only when the folder holds one sourced pack [A6]. A pack-root or `Assets/` root record is not allowed |
| `source` | `Unity Asset Store: <publisher> / <pack title>`, or `original` (the owner's own work), or the named origin |
| `license` | `Standard Unity Asset Store EULA` for store packs, unless the pack ships its own terms (quote them). For `original`, the owner's statement |
| `attributionRequired` / `attribution` | from the licence. The store EULA does not require it; some providers ask for it |
| `commercialUseOk` | `true` only when the licence text says so |
| `aiToolUsed` | `none`, or the tool and the terms checked. **Generated or procedural models must state the generator honestly.** If a script or model came from an AI assistant, name it. Storefront AI disclosures depend on this field |
| `url` | the store page or source |
| `date` | the date the licence was read |

**Rules:**
- Records are written when the files land in TTE, in the same PR, at their TTE paths.
- **Derived work keeps the source's record.** Retextured, re-rigged or LOD-reduced store models are still store assets. The record says so.
- **No rights, no entry.** A file with no licence proof (for example a model from an unlabelled zip) never enters TTE, not even as a placeholder.

---

## 10. Acceptance checklist (per vehicle)

A delivery is accepted by the designer review when all of these hold. A failure is listed with its fix.

1. Hierarchy and names match §4. Chassis, station and kits are separate models.
2. Root at ground origin, +Y up, +Z forward, scale 1 (§2). Round-trip import check recorded.
3. Hull length, width and turret roof within the §2.1 tolerances of the bound chassis rows.
4. Pivots rotate correctly with the §2.2 formulas. The gun pivots at the trunnion.
5. All required sockets present (§4.3), with +Z pointing correctly.
6. Damage meshes for Engine, Tracks (both sides) and Optics present at LOD0 and LOD1, disabled by default (§5).
7. Wreck variant present, same footprint (§6.1).
8. LOD0–LOD3 within the §7.1 budgets, each step at least halving from LOD1 down. Material count within the cap.
9. Collision proxy ≤ 200 triangles, named, no renderer (§7.2).
10. Textures in the §8.2 formats and sizes, OpenGL normals, mask packed. No force colour baked in.
11. Licence record complete and lint-green (§9).
12. Screenshot set at 50, 150 and 400 m from a tactical angle (about 45°), plus a side-by-side silhouette with the other vehicles of its set.

### 10.1 Import acceptance (TTE side, before brief B imports a staged asset)

**The boundary (owner, 2026-11-18):** the `military_assets` agent produces assets and hands them back in `E:\Projects\tte-art-staging\<Key>\`. The requirements it works to are in `E:\Projects\tte-art-staging\requirements\TTE_asset_requirements.md` and the family specs; [vehicle_families/common.md](vehicle_families/common.md) §11 gives each check's family source, so I1–I13 are answerable per family. TTE checks each staged delivery against the list below before any file enters the TTE repository.
- The check runs outside Unity: headless Blender re-import, Python and Pillow, and reading the notes. It never uses TTE's shared Unity slot.
- The designer runs it, or briefs a read-only checker. The result is **PASS** or a fix list, sent to the manager and to the `military_assets` agent through the owner.
- **Brief B (the import and binding) starts only from a PASS.**

| # | Check | How | Fail means |
|---|---|---|---|
| I1 | **Complete and named.** The delivery layout (common §9) and the family hierarchy are present for the declared scope (for example "1a base": no wreck or damage meshes yet). File, object, material and socket names are exact | list the files; Blender re-import and walk the tree | fix list |
| I2 | **Provenance.** `PROVENANCE.md` has every §9 field plus author, input SHA-256 and a change list. `aiToolUsed` is filled honestly. The licence allows commercial use, modification and redistribution in a built game | read it. Recompute the SHA-256 of the named inputs that are reachable | **hard stop**: no import |
| I3 | **No excluded source.** Nothing comes from `leopard-2-a6.zip` or its derivatives. No paid asset unless the owner approved it. No file without licence proof (§9 "no rights, no entry") | the inputs list in `PROVENANCE.md`, and the build script's input paths | **hard stop** |
| I4 | **Axes and origin (§2).** Root identity and scale 1, forward +Z after import, contact patches at y = 0 ± 0.02 m | Blender re-import of each FBX, then compute the Unity axes from the Blender ones. `DELIVERY.md` records the producer's Unity round trip | fix list |
| I5 | **Size (§2.1)** against the chassis rows the model will bind to (hull length, width, turret roof) | measure the named `Hull` and `Turret` meshes | fix list, or a B06 data question with evidence [A4] |
| I6 | **Pivots (§2.2).** `Turret_Pivot` on the ring centre and `Gun_Elevation_Pivot` on the trunnion, at every LOD. Yaw ±90° and the family's pitch range (family spec §2; MBT −8° to +18°) keep the gun seated | rotate in the re-imported scene and sample the barrel-to-mantlet gap | fix list |
| I7 | **Sockets (§4.3).** Every required socket is present under the right parent, with +Z along the effect | walk the tree; check the socket axes | fix list |
| I8 | **Budgets (§7.1).** Triangles per LOD within budget, each step at least halving the count, material count within the cap | count triangles and material slots per FBX | fix list |
| I9 | **Collision proxy (§7.2).** ≤ 200 triangles, the exact names, no material | re-import | fix list |
| I10 | **Textures (§8.2).** PNG at the specified sizes. The normal map is OpenGL (+Y), with the evidence noted. The mask packs R metallic, G occlusion, B 0, A smoothness. No embedded textures in the FBX. No force colour baked in | Pillow: size, mode and channel statistics; spot-check one known raised feature in the normal map | fix list |
| I11 | **Readability.** The renders at 150 and 400 m keep the silhouette class (turret on hull, gun length, distinctive shapes). The generic class models (MBT §8, tracked IFV/APC §9, wheeled §8) look like no real vehicle | designer judgement on `renders\` | fix list |
| I12 | **Delivery note.** `DELIVERY.md` records the counts, measurements, export settings and both round-trip checks, plus what was not verified | read it | fix list |
| I13 | **Size for LFS.** Total bytes of the FBX and PNG files to import are noted for the GitHub LFS quota | `du` | note only |

- §10 above remains the **final** acceptance. It is judged after brief B, with the asset in the scene and the licence record lint-green.
- §10.1 only decides whether brief B may start.

---

## 11. Contract requests (not part of this spec)

These visuals would need new simulation or presentation contracts. They are listed so they are not invented in art or presentation code. The phase architect triaged them [A5]: **none is a contract now**, and each is owned by the phase spec named below. Until that phase lands, the rule in the "Until then" column holds.

| # | Visual wanted | Needs | Owning phase [A5] | Until then |
|---|---|---|---|---|
| C1 | Contact model by class level | ruled [A1] (§3.2) | — (variant-level identification: G04a) | §3.2 table |
| C2 | Enemy hull facing and turret direction | a published contact heading and turret estimate, with a knowledge rule (D2) | G04a | truth-free facing, turret at rest (§3.2) |
| C3 | Per-side track loss (left vs right) | a per-side Tracks module or a side flag | G05 (modules) | presentation picks the side (§5) |
| C4 | Hatch open/closed and crew heads out | the D6 §6 buttoned state in `OwnEntityView` | G07 (crew) | hatches stay closed (§4.4) |
| C5 | Catastrophic vs burned-out wreck (turret blown off) | a wreck cause in the extract | G05 (lifecycle) | one wreck variant (§6.1) |
| C6 | Wreck orientation | rotation in `WorldDeltaView` Wreck, as a knowledge-gated estimate | G05 (known wrecks) | own wrecks use the last own-entity pose; other wrecks use a truth-free facing |
| C7 | Second weapon station yaw/pitch (RWS, commander HMG) | more than one yaw/pitch pair per entity | G04 | extra stations stay at rest |

---

## 12. Decisions in this document

| Decision | Status | Rationale | Alternatives |
|---|---|---|---|
| Separate chassis, station and kit models | Proposed | matches D1 §5.2/§5.6 composition. One cage or ERA kit serves every variant | whole-vehicle duplicates per variant (rejected: duplicate work, breaks binding) |
| Origin at ground contact, +Z forward, metres | Proposed | the simulation pose is a ground point (spec G03a item 2) | origin at hull centre (rejected: needs a per-model offset) |
| Art matches the chassis rows within ±10% / ±0.25 m; the data is authoritative | Accepted [A4] | hull-down and cover legibility | free stylised scale (rejected: art and simulation disagree) |
| Damage meshes only for published modules | Proposed | no invented state | full per-part destruction (deferred: needs contracts) |
| One wreck variant | Proposed | the simulation does not publish the cause of death | per-cause wrecks (C5) |
| FBX delivery; prefabs built in TTE | Proposed | no glTFast in TTE; the editor versions differ | add glTFast (owner decision; not requested) |
| LOD and texture budgets | Proposed, unmeasured | delivery plan §7.2 style; T0/T1 budget | measured once B11 part 3 runs |
| Requirements by vehicle family, with a per-model sheet (2026-11-19) | Active (owner request) | the owner produces many models per family without a new TTE spec each time | one spec per model (rejected: repeated work and drift) |
| Wheeled steering as a `Steer_*` parent pivot; troop exits as named doors or ramps; `Socket_Dismount_*` | Proposed | a wheel must steer and spin on separate axes; exits and dismount points are visual hints only, not driven until a contract publishes them | a single wheel pivot with both rotations (rejected: Euler order breaks spin) |
| Collision proxy for picking only | Confirmed [A2] | the simulation owns hits | — |
| Turret and gun sign convention (§2.2) | Confirmed [A3] | matches `WeaponSimulation` | — |
| Contact model by class level; representative class models, never the true variant | Interim ruling [A1] | variant is world truth (D2) | exact variant (waits for G04a) |
| Art folder inside the content pack | Interim ruling [A6] | DLC carries its own art (G01 §3.6) | `Assets/Art/` (rejected) |
