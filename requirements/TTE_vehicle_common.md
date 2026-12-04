# Vehicle families: common rules

**Status:** Active (designer, 2026-11-19).

**What it is:** the rules every ground-vehicle model follows, whatever its family. Each family spec (MBT, tracked IFV/APC, wheeled APC/IFV) adds only what differs, and refers back here as "Common §N". The rationale behind these rules, and the TTE-side contract notes, are in `docs/design/art/vehicle_art_spec.md` ("the spec"). If this page and the spec disagree, the spec wins; tell TTE.

**For:** the owner and the `military_assets` production side. TTE delivers this page as `E:\Projects\tte-art-staging\requirements\TTE_vehicle_common.md`, a verbatim copy of TTE `main`; the staging README records the commit.

**Document map** (TTE path, then the staging copy):

| Short name | TTE file | Staging copy |
|---|---|---|
| Start here | `docs/design/art/asset_requirements_handoff.md` | `TTE_asset_requirements.md` |
| Common | `docs/design/art/vehicle_families/common.md` | `TTE_vehicle_common.md` |
| MBT | `docs/design/art/vehicle_families/mbt.md` | `TTE_family_mbt.md` |
| Tracked IFV/APC | `docs/design/art/vehicle_families/tracked_ifv_apc.md` | `TTE_family_tracked_ifv_apc.md` |
| Wheeled | `docs/design/art/vehicle_families/wheeled_apc_ifv.md` | `TTE_family_wheeled_apc_ifv.md` |
| Not yet needed | `docs/design/art/vehicle_families/not_yet_needed.md` | `TTE_family_not_yet_needed.md` |
| Model sheet | `docs/design/art/vehicle_families/model_sheet_template.md` | `TTE_model_sheet_template.md` |

---

## 1. How a new model is made

1. **Pick the family** (MBT, tracked IFV/APC, wheeled). A vehicle that fits none of them waits until TTE writes its family spec (see "Not yet needed").
2. **Fill in a model sheet** from the template, as `E:\Projects\tte-art-staging\<Key>\MODEL_SHEET.md`. The sheet is the only per-model document. It names the vehicle, its dimensions and its deviations from the family spec.
3. **Build to Common plus the family spec**, with the sheet's deviations.
4. **Deliver** to `E:\Projects\tte-art-staging\<Key>\` (§9), with `PROVENANCE.md` and `DELIVERY.md`, and tell TTE through the owner.
5. **TTE checks the delivery** (§11, I1–I13), then imports it. A delivered model still waits on the TTE-side items in §12 before it is playable.

No new TTE spec is needed per model. TTE writes a new document only for a new family, or when a sheet asks for a deviation the family spec does not allow.

---

## 2. Units, axes and origin

| Rule | Value |
|---|---|
| Unit | 1 unit = 1 metre, real dimensions. No stylised scale |
| Axes after Unity import | +Y up, **+Z forward** (hull front), +X right |
| Root | position 0, identity rotation, scale 1 after import. All transforms applied before export |
| Origin | on the ground under the hull footprint centre. Track or wheel contact patches touch y = 0 **± 0.02 m**, at rest load (no suspension droop) |

`_L` is the vehicle's left (−X) and `_R` its right (+X), seen from the driver's seat. Numbering starts at the front: `_01` is the front-most.

---

## 3. Size must match TTE's chassis data

The simulation moves, hides and aims at a vehicle using its **chassis data**: hull half-length, hull half-width and three sight sample heights. The model must agree with the chassis it is bound to, so a hull-down tank looks hull-down.

| Measure (named parts only) | Matches | Tolerance |
|---|---|---|
| Hull length, without gun overhang, cage, stowage or ramp | 2 × `hull_half_length` | ±10% |
| Hull width over tracks, wheels or skirts | 2 × `hull_half_width` | ±10% |
| Roof height: the top of the turret armour, or the hull roof if there is no turret (not antennas, sights or RWS) | the highest `sample_height_n` | ±0.25 m |

**Rules:**
- Measure from the named `Hull` and `Turret` meshes only. A whole-model bounding box includes the barrel and antennas, so it does not compare.
- **TTE's data is authoritative.** A model outside tolerance is fixed in the art. The exception: you have published dimensions showing the data is wrong. Report them, and TTE raises a data question. Never rescale silently.
- **Where no chassis row exists yet** (the family spec says which), build to the vehicle's published real dimensions, give the source on the model sheet, and report all three measures in `DELIVERY.md`. TTE runs the size check when the row lands. Chassis rows always come from published sources, never from the art.
- Each family spec gives a **dimension range** for its family. A measure outside the range is a sign of a wrong scale or a wrong family, and is queried.

---

## 4. Pivots, signs and the station

A vehicle is delivered as **separate models**: a chassis, a weapon station (the turret, RWS or pintle mount), and one model per kit. TTE builds them into one prefab.

- `Turret_Pivot` sits on the turret ring centre at ring height, or on the mount's yaw axis for an RWS or pintle. It rotates about local Y only. **Positive yaw turns the gun from +Z towards +X** (clockwise seen from above). TTE sets `localRotation = Euler(0, yaw°, 0)`.
- `Gun_Elevation_Pivot` sits on the **trunnion axis** (inside the mantlet or cradle, at the breech end, not the muzzle). It rotates about local X only. TTE sets `Euler(−pitch°, 0, 0)`, so a positive pitch raises the gun.
- At rest, both pivots have identity rotation, and the gun lies level along +Z.
- **No per-model offsets.** Prove it: yaw ±90°, and pitch over the family's elevation range (or the sheet's real limits), with the gun staying seated in its opening. Report the numbers.
- Both pivots exist at **every** LOD, at the same position at every LOD (within 1 mm).
- Moving parts sit only under the pivot that moves them. No turret mesh under the chassis, and no gun mesh under the turret root.
- The chassis carries `Socket_TurretRing`, coincident with `Turret_Pivot` at rest.
- A vehicle with no station (unarmed) has no station model and no `Socket_TurretRing`.
- The simulation publishes **one** yaw/pitch pair per vehicle today. A second station (for example a commander's MG) is modelled with its own pivot pair but stays at rest.

---

## 5. Shared parts and names

Names are exact, case-sensitive ASCII. TTE code finds parts by name, so a renamed node breaks the binding. Each family spec gives the full hierarchy; these parts are common to all families:

| Part | Model | Rule |
|---|---|---|
| `<Key>_Chassis` | chassis | root, at the ground origin |
| `Hull` | chassis | hull armour shell |
| `Hull_EngineDeck` | chassis | separate mesh over the engine, wherever the engine is (front or rear). Engine damage swaps it |
| `Hull_Details` | chassis | lights, tools, stowage (merge-friendly) |
| `Hatch_Driver` | chassis | hinged mesh, closed |
| `Running_L`, `Running_R` | chassis | running-gear groups (family spec) |
| `<Key>_Station` | station | root |
| `Turret_Pivot` > `Turret` | station | armour shell (or the RWS body) |
| `Turret_Ring` | station | separate mesh, if there is a ring |
| `Turret_Optics` | station | separate mesh: sight heads. Optics damage swaps it |
| `Turret_Details` | station | stowage, antennas, rails |
| `Gun_Elevation_Pivot` > `Gun_Mantlet`, `Gun_Barrel` | station | main weapon |
| `Marking_*` | under the part it sits on | national markings and numbers, as a separate mesh or decal layer, so TTE can hide them |
| `<Key>_Kit_<Name>` | kit | a separate model attached at `Socket_Kit_<Name>`. Never baked in, and never a whole duplicate vehicle |

**Hatches, doors and ramps** are separate meshes with the pivot on the hinge, closed at rest. Name each in the family spec's form. TTE prepares them but does not drive them yet: the simulation does not publish hatch or door state.

If a required part cannot be split cleanly from a source mesh, say so in `DELIVERY.md`.

---

## 6. Sockets

Sockets are empties (FBX nulls) with no mesh. +Z points along the effect direction and +Y is up. **Sockets are visual only:** projectile origin, sight rays and aim come from the simulation.

These sockets are common. The family spec adds its own.

| Socket | Parent | Required |
|---|---|---|
| `Socket_TurretRing` | chassis | yes, if there is a station |
| `Socket_Muzzle_Main` | `Gun_Elevation_Pivot`, at the muzzle face | yes, if armed |
| `Socket_Muzzle_Coax` | `Gun_Elevation_Pivot` | if the coax port is visible |
| `Socket_Muzzle_RoofMG` | the roof MG's pivot, or `Turret_Pivot` | if fitted |
| `Socket_Sight_Gunner`, `Socket_Sight_Commander` | `Turret_Pivot`, at the aperture | yes, if there is a station with sights |
| `Socket_Sight_Driver` | chassis | yes |
| `Socket_Smoke_L_01…`, `Socket_Smoke_R_01…` | `Turret_Pivot` or chassis | if tubes are modelled |
| `Socket_Exhaust_01…` | chassis | yes |
| `Socket_FX_Engine` | chassis, over the engine | yes |
| `Socket_FX_Ammo` | chassis, above the main ammunition stowage | yes, if armed |
| `Socket_FX_Hull` | chassis, hull centre at deck height | yes |
| `Socket_Crew_Commander`, `_Gunner`, `_Driver` | the hatch's parent, at the opening | yes, per crew hatch that exists |
| `Socket_Kit_<Name>` | chassis or `Turret_Pivot` | per kit |

Socket positions are taken from LOD0. Lower LODs need not repeat them.

---

## 7. Damage meshes and wreck

### 7.1 Damage meshes (production pass)

The simulation tracks module damage: Engine, Tracks (the running gear), TurretMechanism, Optics, Ammunition and Crew. Art shows three of them:

| Module | Damage mesh | Shows |
|---|---|---|
| Engine | `Damage_EngineDeck` | a scorched or blown engine deck |
| Running gear ("Tracks" in the simulation) | per the family spec, both sides | a thrown track, or a destroyed wheel |
| Optics | `Damage_Optics` | smashed sight heads |

**Rules:**
- A damage mesh is a sibling of the intact part, under the same parent. TTE keeps it hidden until needed.
- Needed at LOD0 and LOD1 only.
- **The `Damage_` prefix is used only for damage meshes, and only inside the chassis and station files.** Never in wreck, collision or kit files, and never on another object. TTE hides every `Damage_*` object it finds there.
- No other damage meshes. Do not model damage that implies a capability the simulation lacks, such as a blown-off gun.

### 7.2 Wreck (production pass)

- Files: `<Key>_Wreck_LOD0.fbx` and `<Key>_Wreck_LOD2.fbx`.
- The same chassis and station geometry as the intact vehicle, with the `<Key>_Burnt` material.
- Running gear sagging or broken, optics blackened.
- **Turret on, at rest.** One wreck serves every cause of death.
- **The same footprint and height as the intact vehicle**, because the simulation uses the wreck as cover.

---

## 8. LOD, collision, materials and textures

### 8.1 LOD rules

Each family spec gives its triangle budgets. These rules apply to all:
- **Each LOD step at least halves the triangles**, including LOD0 → LOD1. Totals are over chassis, station and fitted kits.
- Materials: LOD0 ≤ 3, LOD1 ≤ 2, LOD2 and LOD3 exactly 1.
- LOD2 and LOD3 keep the **silhouette class**: the shapes the family spec lists. That is what tells one vehicle from another at range.
- Wheel pivots and damage meshes stop at LOD1. At LOD2 and below, the running gear is one mesh per side.
- Files: `<Key>_Chassis_LOD0…3.fbx`, `<Key>_Station_LOD0…3.fbx`. LOD switch distances are set in TTE, not in the files.
- Kits (each): ≤ 3,000 / 1,000 / 300 triangles at LOD0/1/2, none at LOD3; they share the host's materials.

### 8.2 Collision proxy

- File: `<Key>_Collision.fbx`. It is used for mouse picking only, never for hits.
- `Collision_Hull`, plus `Collision_Turret` under a `Turret_Pivot` empty at the same position (if there is a station). `Collision_Front` and `Collision_Rear` are optional.
- 1–4 convex boxes or hulls, **≤ 200 triangles** in total, within about 0.2 m of the silhouette, without the barrel or antennas.
- No materials.

### 8.3 Materials

Material slots in the FBX (no custom shaders; TTE builds URP Lit materials):
- `<Key>_Body`: hull, turret, gun and kits;
- `<Key>_Running`: tracks, wheels and tyres. Wheels may sit on the Body sheet if the source maps them there; say so in `DELIVERY.md`;
- optionally `<Key>_Glass`;
- the wreck uses `<Key>_Burnt`.

**Never bake force colour into the albedo.** A real camouflage scheme is fine. TTE adds selection and force markers itself.

### 8.4 Textures

PNG files beside the FBX, in `textures\`, never embedded:

| File | Size | Encoding |
|---|---|---|
| `<Key>_<Mat>_BaseColor.png` | Body 2048², Running 1024², Glass 256², Burnt 2048² | sRGB, no baked lighting |
| `<Key>_<Mat>_Normal.png` | same | linear, **OpenGL (+Y)**. Flip G if the source is DirectX, and report the evidence |
| `<Key>_<Mat>_Mask.png` | same | linear. R = metallic, G = occlusion (white if none), B = 0, A = smoothness (1 − roughness) |

- Downsize 4K sources with Lanczos.
- Target texel density is 128–192 px/m on the body, ≥ 128 px/m on running gear.
- **Metallic:** painted surfaces are not metal. Keep R low (near 0) on painted armour, and high only on bare steel (track pins, worn edges). TTE cannot correct an over-metallic mask with a material setting.
- Track UVs run along V, so scrolling is a V offset. One full V repeat equals a whole number of track links.

### 8.5 FBX export

- Binary FBX 7.4 or later, scale 1, metric units, all transforms applied, textures not embedded.
- **Prove the export** in two ways, and record both in `DELIVERY.md`:
  1. re-import each FBX into a fresh Blender scene: identity root, gun along forward, contact patches at 0, names, parents and triangle counts as specified;
  2. import into a **scratch Unity project** (for example the `military_assets` project): +Y up, +Z forward, identity root and scale 1, and the pivots follow §4.
- **Only FBX and PNG files cross into TTE.** No `.prefab`, `.mat`, `.asset` or `.meta` files: TTE runs a different editor version and builds its own prefabs.

---

## 9. Delivery layout

Hand back each model in `E:\Projects\tte-art-staging\<Key>\`, outside every repository. **The folder name is exactly `<Key>`**: no suffix, prefix or reordering. A folder under another name is a naming deviation that must be reported.

```text
E:\Projects\tte-art-staging\<Key>\
├── MODEL_SHEET.md                                  (filled from the template)
├── <Key>_Chassis_LOD0.fbx … _LOD3.fbx
├── <Key>_Station_LOD0.fbx … _LOD3.fbx              (if there is a station)
├── <Key>_Collision.fbx
├── <Key>_Wreck_LOD0.fbx, <Key>_Wreck_LOD2.fbx      (production pass)
├── <Key>_Kit_<Name>_LOD0.fbx …                     (if any)
├── textures\<Key>_<Mat>_{BaseColor,Normal,Mask}.png
├── renders\    LOD0–LOD3 at about 45° from 50, 150 and 400 m;
│               front, side and top orthographic views of LOD0;
│               a side-by-side silhouette with the other vehicles of its family
├── source\     .blend and working files (not imported by TTE)
├── PROVENANCE.md
└── DELIVERY.md
```

- No other files in the folder root. Stray or duplicate files are reported, and are not imported.
- `<Key>` is PascalCase ASCII (`T72B3`, `Leopard2A5`, `BMP2`). It is used in every file, object and material name.

**`DELIVERY.md` contains:**
- the delivery scope (for example "base" or "production pass");
- the triangle and material counts per FBX and LOD;
- the pivot and socket positions at rest, and the rotation-proof numbers;
- the §3 measurements against the target or the published dimensions;
- the wheel radius per axle or road-wheel station, and the track link pitch (TTE needs both to spin wheels and scroll tracks at the right rate);
- the normal-map convention and its evidence, and the track-UV direction;
- the export settings, with the Blender and Unity round-trip results;
- every deviation from the family spec, with a reason;
- what was not done, or not verified; open questions, each with the default you used.

---

## 10. Provenance, licences and exclusions

**`PROVENANCE.md`**, per source used. TTE copies it into its licence register, so every field is needed:

| Field | Content |
|---|---|
| `source` | `Unity Asset Store: <publisher> / <pack title>`, or `original` (the owner's or our own work), or the named origin |
| `author` | the publisher, creator or person |
| `license` | the licence name, for example `Standard Unity Asset Store EULA`. Quote the terms if the pack ships its own |
| `attributionRequired` / `attribution` | from the licence |
| `commercialUseOk` | `true` only if the licence text says so |
| `url` | the store or source page (blank if there is none) |
| `aiToolUsed` | `none`, or every tool that made or changed the files. Be honest: an AI agent doing the build counts |
| `date` | the date the licence was read |
| inputs | each input file path, with SHA-256 |
| outputs | each delivered file, with SHA-256 |
| changes | what was done to the source. Derived work keeps the source's licence |

**Hashes:** SHA-256 over the file bytes exactly as staged. Text files (scripts, notes) change hash when line endings are converted, so stage them byte-for-byte and do not let a tool rewrite CRLF/LF afterwards.

**Exclusions (owner, 2026-11-18):**
- `leopard-2-a6.zip` is excluded permanently, with everything derived from it.
- **No paid assets** unless the owner approves. Already-owned packs (such as Kucher) and free assets are fine.
- A free asset is usable only with a clear licence: a known author, and commercial use, modification and redistribution in a built game all allowed.
- **No rights, no entry.** A file with no licence proof is never delivered, not even as a placeholder.

---

## 11. TTE's delivery check (§10.1 of the spec, I1–I13)

TTE checks each staged delivery before any file enters the TTE repository. The check runs outside Unity (Blender re-import, Python, reading the notes). The result is **PASS** or a numbered fix list. The family spec column says where each family's values come from, so every check is answerable per family.

| # | Check | Family values from | Fail means |
|---|---|---|---|
| I1 | Complete and named for the declared scope; folder named exactly `<Key>`; `MODEL_SHEET.md` present | family §Hierarchy, plus the sheet's deviations | fix list |
| I2 | Provenance complete (§10), `aiToolUsed` honest, licence allows commercial use, modification and redistribution | Common §10 | **hard stop** |
| I3 | No excluded source, no unapproved paid asset, no file without licence proof | Common §10 | **hard stop** |
| I4 | Axes and origin (§2): root identity, scale 1, +Z forward, contact at y = 0 ± 0.02 m | Common §2 | fix list |
| I5 | Size (§3) against the chassis row, or the published dimensions where no row exists; inside the family range | family §Dimensions, and the sheet | fix list, or a data question with evidence |
| I6 | Pivots (§4) at every LOD; yaw ±90° and the family's pitch range keep the gun seated | family §Station | fix list |
| I7 | Sockets (§6 plus the family's own) under the right parent, +Z along the effect | family §Sockets | fix list |
| I8 | Triangles per LOD within budget, each step at least halving; material count | family §Budgets, Common §8.1 | fix list |
| I9 | Collision proxy (§8.2) | Common §8.2 | fix list |
| I10 | Textures (§8.4): sizes, OpenGL normal evidence, mask packing, no embedded textures, no force colour | Common §8.4 | fix list |
| I11 | Readability: the 150 m and 400 m renders keep the family's silhouette features; a generic class model looks like no real vehicle | family §Silhouette | fix list |
| I12 | `DELIVERY.md` complete (§9) | Common §9 | fix list |
| I13 | Total FBX and PNG bytes, for the Git LFS quota | — | note only |

---

## 12. From delivered model to playable

**Art alone does not put a model in the game.** After a delivery passes the check, TTE must do the following before the model shows up in play. Until these are done, a delivered model waits.

| # | TTE work, per model | Who and when |
|---|---|---|
| T1 | **Import:** copy the FBX and PNG files into `Assets/Content/<Pack>/Art/Vehicles/<Key>/` (Git LFS), set the importers, build URP materials, build the view prefab and the wreck prefab with the editor prefab builder, and add the licence record | a TTE import job in the shared Unity slot |
| T2 | **Chassis data:** the vehicle's chassis rows (size, sight heights, mobility, armour, modules). Rows come from published sources through the equipment-data lane (B06) and the architect admits them. A family without any chassis yet (see the family spec) waits for the phase that adds it | data lane plus architect; the family spec says when |
| T3 | **Weapon and variant data:** the weapon station, ammunition and the vehicle variant (archetype) that combines chassis, station and kits under a content key such as `plc.mbt.b` | content work in the phase that fields the vehicle |
| T4 | **ViewBinding entry:** map the variant's content key to the view prefab (own vehicles). A model can also serve as a contact model, keyed by faction and class (representative) or by class alone (generic) | the import job (T1) or a small follow-up |
| T5 | **A mission or scenario that fields it:** a force setup that uses the variant | mission content |
| T6 | **Checks:** the binding tests, and a designer screenshot judgement in the scene | the import job |

**Current limits (2026-11-19):**
- Own vehicles: the binding path exists on `main`; the first model, the Leopard 2A5 bound to `plc.mbt.b`, is being imported in PR 143.
- Contact models (how enemies look): the binding can hold them, but the scenario still draws enemy contacts as markers. Showing contact models needs a TTE presentation change first.
- Only the generic MBT chassis exists today (`plc.chassis.mbt`). Per-vehicle MBT rows, IFV chassis and wheeled chassis come later (see each family spec).
