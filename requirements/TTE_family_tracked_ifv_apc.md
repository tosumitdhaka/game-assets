# Family spec: tracked IFV and APC

**Status:** Active (designer, 2026-11-19). Read with Common (`vehicle_families/common.md`, staging `TTE_vehicle_common.md`). This page adds only what is specific to tracked troop carriers.

**Covers:** tracked vehicles that carry a dismount squad.
- **IFV:** a turret with an autocannon, often with an ATGM launcher (for example BMP-2, BMP-3, M2 Bradley, CV90, Puma, Marder).
- **APC:** a light station (RWS, pintle MG or small turret) or none (for example M113, MT-LB).

**Not covered:** wheeled troop carriers (see Wheeled); tracked SPGs (see "Not yet needed").

---

## 1. Hierarchy

Chassis model:

```text
<Key>_Chassis
├── Hull
├── Hull_EngineDeck            (front on many IFVs, for example BMP-2 front right; rear on others)
├── Hull_Details               trim vane, stowage, lights (merge-friendly)
├── Hatch_Driver
├── Hatch_Troop_01 … _NN       roof troop hatches over the compartment, hinged, closed
├── Door_Rear_L, Door_Rear_R   rear troop doors: pivot on the vertical hinge, local +Y = hinge axis, closed
│   (or)
├── Ramp_Rear                  rear ramp: pivot on the bottom hinge, local +X = hinge axis, closed (up)
├── Running_L
│   ├── RoadWheel_L_01 … _NN
│   ├── Roller_L_01 …          optional
│   ├── Idler_L
│   ├── Sprocket_L
│   └── Track_L
├── Running_R
├── Socket_TurretRing          (if there is a station)
├── Socket_* (Common §6 and §3 below)
└── Damage_EngineDeck, Damage_Track_L, Damage_Track_R
```

- **Exactly one rear-exit form:** doors (`Door_Rear_L/_R`) or a ramp (`Ramp_Rear`), as the real vehicle has. A ramp with a door inside it is `Ramp_Rear` with a child `Door_Ramp`. The model sheet states which.
- Firing ports and vision blocks are details (`Hull_Details`), with no sockets.

Station model (IFV turret):

```text
<Key>_Station
└── Turret_Pivot
    ├── Turret
    ├── Turret_Ring
    ├── Turret_Optics
    ├── Turret_Details
    ├── Hatch_Commander, Hatch_Gunner
    ├── Launcher_ATGM            (if fitted) the launcher, under Turret_Pivot; fixed at rest
    │   └── Socket_Launcher_ATGM_01 …
    ├── Socket_* (station sockets)
    ├── Damage_Optics
    └── Gun_Elevation_Pivot
        ├── Gun_Mantlet
        ├── Gun_Barrel           the autocannon
        └── Socket_Muzzle_Main, Socket_Muzzle_Coax
```

- **APC with an RWS or pintle MG:** the same station form, with `Turret_Pivot` on the mount's yaw axis and no `Turret_Ring`. `Turret` is the mount body.
- **APC with no weapon:** no station model and no `Socket_TurretRing`.
- An ATGM launcher that elevates on its own gets `Launcher_Elevation_Pivot` under `Turret_Pivot`. It stays at rest: the simulation publishes one yaw/pitch pair (Common §4).

## 2. Station and elevation

- **Default pitch-proof range: −5° to +60°** for an IFV autocannon (many elevate to +60° or more), −5° to +45° for an RWS or pintle MG. The model sheet states the real limits if they differ.
- Record a turret offset (BMP-2 and most IFVs have the turret off-centre or set forward) as the `Socket_TurretRing` position on the sheet.

## 3. Sockets

Common §6 applies. Tracked IFV/APC additions:

| Socket | Parent | Required |
|---|---|---|
| `Socket_Dismount_01 …` | chassis, on the ground (y = 0) just outside the rear exit, +Z pointing away from the vehicle | yes: one per exit (doors: one each; ramp: one) |
| `Socket_Launcher_ATGM_01 …` | `Launcher_ATGM` (or its elevation pivot), at the tube mouth | if an ATGM launcher is fitted |
| `Socket_Crew_Troop_01 …` | chassis, at each roof troop hatch opening | yes, per troop hatch |

`Socket_FX_Ammo` sits above the main ammunition stowage. For an IFV that is usually the turret basket, so it goes on the chassis at the ring centre, about deck height.

## 4. Running-gear damage (the "Tracks" module)

As MBT: `Damage_Track_L` and `Damage_Track_R`, a thrown or broken track on each side.

## 5. Dimensions

**No IFV or APC chassis row exists yet.** Build to the vehicle's **published real dimensions**, give the source on the model sheet, and report the three measures (Common §3) in `DELIVERY.md`. The size check runs against the chassis row when the phase that fields the first IFV adds it (IFVs enter at milestone M3).

| Measure | Family range (sanity) | Example (published) |
|---|---|---|
| Hull length | 4.8–7.8 m | BMP-2 about 6.7 m; M113 about 4.9 m |
| Hull width | 2.6–3.8 m | BMP-2 about 3.15 m |
| Roof height (turret armour, or hull roof if no turret) | 1.9–3.2 m | BMP-2 about 2.45 m |

The example figures are orientation only. The sheet's sourced figures are what the model is built to.

## 6. Budgets

| LOD | Triangles | Materials |
|---|---|---|
| LOD0 | ≤ 16,000 | ≤ 3 |
| LOD1 | ≤ 6,500 | ≤ 2 |
| LOD2 | ≤ 2,500 | 1 |
| LOD3 | ≤ 700 | 1 |
| Wreck LOD0 / LOD2 | ≤ 10,000 / ≤ 1,800 | ≤ 2 / 1 |

## 7. Silhouette features (kept at LOD2 and LOD3)

- the long, low troop hull, and the turret's size and position (small and set forward, or central);
- the autocannon's length, and the ATGM launcher when fitted;
- the road-wheel count;
- the rear doors or ramp shape; the trim vane on amphibious hulls.

What must read at range: **IFV vs MBT** (smaller turret, thinner gun, longer box hull) and **IFV vs APC** (turret vs RWS or none).

## 8. Shared vehicles and markings

When two factions field the same vehicle (BMP-2 is the planned case), one model serves both. The difference is a `Marking_*` set per faction (Common §5), and optionally the camouflage. Deliver one `Marking_*` set per faction named on the model sheet.

## 9. Generic class model: `GenericIFV`

Shown for enemy contacts known only as "IFV". It must look like **no real vehicle or faction**.

| Rule | Value |
|---|---|
| Look | a tracked troop hull with a small autocannon turret. No markings or distinctive shapes. Neutral grey albedo |
| Size | a typical IFV inside the §5 ranges; report the measures |
| Hierarchy | `GenericIFV_Chassis` (`Hull`, `Running_L/R`, `Socket_TurretRing`) and `GenericIFV_Station` (`Turret_Pivot` > `Turret`, `Gun_Elevation_Pivot` > `Gun_Barrel`, `Socket_Muzzle_Main`) |
| LODs | LOD2 ≤ 2,500 and LOD3 ≤ 700 triangles only |
| Material | one, `GenericIFV_Body`, 1024² set |
| Not needed | damage meshes, wreck, kits, hatches, doors, other sockets |
| Collision | per Common §8.2 |

## 10. Playable path (Common §12)

| Item | Tracked IFV/APC status (2026-11-19) |
|---|---|
| Chassis (T2) | **none.** The first phase that fields an IFV (milestone M3) adds the IFV chassis with its full key set; per-vehicle rows come via B06 from published sources |
| Variant (T3) | none yet |
| Binding (T4) | possible as soon as a variant exists |
| Contact display | waits on a TTE presentation change |

So an IFV or APC model delivered now **waits**: until M3 it cannot be an own vehicle. It can serve earlier only as a representative contact model, once enemy contacts show models.

## 11. Check sheet (Common §11, tracked IFV/APC values)

- **I1:** the §1 trees, with exactly one rear-exit form; the declared scope.
- **I5:** published dimensions with a source on the sheet, inside the §5 ranges (no chassis row yet; recorded as such).
- **I6:** the §2 pitch range, or the sheet's limits; N/A for an unarmed APC.
- **I7:** Common §6 plus `Socket_Dismount_*`, `Socket_Crew_Troop_*`, and `Socket_Launcher_ATGM_*` if fitted.
- **I8:** the §6 budgets.
- **I11:** the §7 features; IFV vs MBT reads at 400 m.
