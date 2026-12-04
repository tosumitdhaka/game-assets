# Family spec: main battle tank (MBT)

**Status:** Active (designer, 2026-11-19). Read with Common (`vehicle_families/common.md`, staging `TTE_vehicle_common.md`). This page adds only what is specific to MBTs.

**Covers:** tracked, turreted tanks with a large-calibre main gun (for example T-72B3, Leopard 2A5, T-90, M1, Challenger). **Not covered:** tracked SPGs and tank destroyers without a rotating turret (see "Not yet needed").

**Delivered so far:** Leopard 2A5 (Kucher source; base passed the delivery check 2026-11-19; import in PR 143). It is the reference build for this family.

---

## 1. Hierarchy

Chassis model:

```text
<Key>_Chassis
├── Hull
├── Hull_EngineDeck            (rear on most MBTs)
├── Hull_Details
├── Hatch_Driver
├── Running_L
│   ├── RoadWheel_L_01 … _NN   one mesh per road wheel, pivot at the wheel centre, spins about local X
│   ├── Roller_L_01 …          return rollers, optional (may be merged into Running_L)
│   ├── Idler_L                pivot at the centre
│   ├── Sprocket_L             pivot at the centre
│   └── Track_L                continuous belt; UVs run along V
├── Running_R                  mirror
├── Socket_TurretRing
├── Socket_* (Common §6)
└── Damage_EngineDeck, Damage_Track_L, Damage_Track_R
```

Station (turret) model:

```text
<Key>_Station
└── Turret_Pivot
    ├── Turret
    ├── Turret_Ring
    ├── Turret_Optics
    ├── Turret_Details
    ├── Hatch_Commander, Hatch_Gunner (and Hatch_Loader if the tank has a loader)
    ├── Socket_* (station sockets)
    ├── Damage_Optics
    └── Gun_Elevation_Pivot
        ├── Gun_Mantlet
        ├── Gun_Barrel
        └── Socket_Muzzle_Main, Socket_Muzzle_Coax
```

- Track belts must be static meshes (bake any track armature before export).
- At LOD2 and below, `Running_L`/`_R` may be one merged mesh per side.

## 2. Station and elevation

- **Default pitch-proof range: −8° to +18°.** If the real gun's limits differ, the model sheet states them and the proof uses them.
- A roof MG on its own mount gets its own pivot pair (`RoofMG_Pivot`, `RoofMG_Elevation_Pivot`) under `Turret_Pivot`, with `Socket_Muzzle_RoofMG`. It stays at rest (Common §4).
- A **turret offset** (a ring not on the hull centre line, or set forward or back) is normal; record the `Socket_TurretRing` position on the sheet. The rest pose still has identity rotation.

## 3. Sockets

Common §6 applies in full. MBT additions:

| Socket | Parent | Required |
|---|---|---|
| `Socket_Crew_Loader` | the loader hatch's parent | if the tank has a loader |

## 4. Running-gear damage (the "Tracks" module)

`Damage_Track_L` and `Damage_Track_R`: a thrown or broken track, with the belt lying behind the sprocket and the run partly missing. Both sides are required.

## 5. Dimensions

| Measure | Target: TTE chassis row today | Family range (sanity) |
|---|---|---|
| Hull length | 7.2 m (2 × `plc.chassis.mbt.hull_half_length` 3.6), ±10% | 6.5–8.0 m |
| Hull width | 3.6 m (2 × `hull_half_width` 1.8), ±10% | 3.3–3.9 m |
| Turret roof height | 2.3 m (`sample_height_2`), ±0.25 m | 2.1–2.7 m |

- Today only the generic MBT chassis exists, so every MBT is checked against it.
- Per-vehicle MBT rows (for example a Leopard 2A5 row) arrive through the equipment-data lane (B06) from published sources. The size check is then re-run against the vehicle's own row.
- Give the vehicle's published dimensions, with a source, on the model sheet in any case.

## 6. Budgets

| LOD | Triangles | Materials |
|---|---|---|
| LOD0 | ≤ 20,000 | ≤ 3 |
| LOD1 | ≤ 8,000 | ≤ 2 |
| LOD2 | ≤ 3,000 | 1 |
| LOD3 | ≤ 800 | 1 |
| Wreck LOD0 / LOD2 | ≤ 12,000 / ≤ 2,000 | ≤ 2 / 1 |

## 7. Silhouette features (kept at LOD2 and LOD3)

- turret on hull, and the turret's shape (wedge add-on armour, rounded cast turret, rear bustle);
- gun length and overhang;
- the road-wheel count (as a merged mesh or texture) and the side skirts;
- ERA bricks, cages or other kits when fitted.

## 8. Generic class model: `GenericMBT`

Shown for enemy contacts known only as "MBT". It must look like **no real vehicle or faction**.

| Rule | Value |
|---|---|
| Look | a simplified hull with a large-gun turret block. No markings, ERA pattern or distinctive turret shape. Neutral grey albedo |
| Size | meets the §5 targets |
| Hierarchy | `GenericMBT_Chassis` (`Hull`, `Running_L/R`, `Socket_TurretRing`) and `GenericMBT_Station` (`Turret_Pivot` > `Turret`, `Gun_Elevation_Pivot` > `Gun_Barrel`, `Socket_Muzzle_Main`). Pivots and axes per Common §2 and §4 |
| LODs | LOD2 ≤ 3,000 and LOD3 ≤ 800 triangles only, named `_LOD2` and `_LOD3` |
| Material | one, `GenericMBT_Body`, 1024² set (BaseColor, Mask; Normal optional) |
| Not needed | damage meshes, wreck, kits, hatches, other sockets |
| Collision | per Common §8.2 |

A model sheet is still filled for it (real vehicle: "none, generic").

## 9. Playable path (Common §12)

| Item | MBT status (2026-11-19) |
|---|---|
| Chassis (T2) | generic `plc.chassis.mbt` exists; per-vehicle rows via B06 |
| Variant (T3) | placeholder archetypes `plc.mbt.a` and `plc.mbt.b` exist in the M0 content |
| Binding (T4) | own-vehicle binding exists; Leopard 2A5 → `plc.mbt.b` in PR 143 |
| Contact display | waits on a TTE presentation change (enemies are markers today) |

So a new MBT model can be bound as an own vehicle soon after its import, by giving it a variant key; a new archetype key needs content work (T3).

## 10. Check sheet (Common §11, MBT values)

- **I1:** the §1 trees; the declared scope (base: no `Damage_*` or wreck; production pass: all).
- **I5:** the §5 targets and ranges.
- **I6:** pitch −8° to +18°, or the sheet's limits.
- **I7:** Common §6, plus `Socket_Crew_Loader` if there is a loader.
- **I8:** the §6 budgets.
- **I11:** the §7 features.
