# Family spec: wheeled APC and IFV

**Status:** Active (designer, 2026-11-19). **Production not yet scheduled:** no wheeled vehicle is in the current vehicle set, and no wheeled chassis exists. The spec is complete so the owner can build ahead. A delivered model waits on TTE (§10). Read with Common (`vehicle_families/common.md`, staging `TTE_vehicle_common.md`).

**Covers:** armoured wheeled troop carriers and wheeled IFVs, 4×4 to 8×8 (for example BTR-80/82, Stryker, Boxer, Patria AMV, VBL). **Not covered:** soft-skin trucks and utility vehicles (see "Not yet needed").

---

## 1. Hierarchy

Chassis model:

```text
<Key>_Chassis
├── Hull
├── Hull_EngineDeck
├── Hull_Details
├── Hatch_Driver
├── Hatch_Troop_01 … _NN               roof troop hatches, hinged, closed
├── Door_Rear_L / Door_Rear_R           rear doors (local +Y = hinge axis), or
├── Ramp_Rear                           rear ramp (local +X = hinge axis), or
├── Door_Side_L_01 … / Door_Side_R_01 … side doors (local +Y = hinge axis); as the real vehicle has
├── Running_L
│   ├── Steer_L_01                      steered axle only: pivot at the wheel centre, yaw about local Y, identity at rest
│   │   └── Wheel_L_01                  pivot at the wheel centre, spins about local X
│   ├── Steer_L_02 > Wheel_L_02         (second steered axle, if any)
│   ├── Wheel_L_03                      unsteered axle: the wheel directly under Running_L
│   └── Wheel_L_04
├── Running_R                           mirror
├── Socket_TurretRing                   (if there is a station)
├── Socket_* (Common §6 and §3 below)
└── Damage_EngineDeck
```

- **Per axle:** one `Wheel_<side>_<NN>` per wheel, numbered by axle from the front (`_01` = front axle). A steered axle wraps its wheels in `Steer_<side>_<NN>` so the wheel can both steer and spin. The model sheet lists which axles steer.
- Suspension arms and hubs are details: merge them into `Running_L`/`_R` or `Hull_Details`. Suspension movement is not simulated, so wheels sit at rest load and are not driven up or down.
- Steering is prepared, not driven: the simulation does not publish a steer angle, so `Steer_*` stays at rest for now. Wheel spin is driven from speed (give each axle's wheel radius in `DELIVERY.md`).
- Tyres use `<Key>_Running`.
- **Exits:** model the real vehicle's exits (rear doors, ramp, side doors, or a combination). State them on the model sheet.

Station model: as in the tracked IFV/APC spec §1. A turret (`Turret_Ring` present) or an RWS or pintle mount (`Turret_Pivot` on the mount's yaw axis), or none for an unarmed vehicle.

## 2. Station and elevation

- **Default pitch-proof range:** −5° to +60° for a turret with a heavy MG or autocannon (BTR-80's turret elevates to about +60°); −5° to +45° for an RWS or pintle. The sheet states the real limits.
- Record the `Socket_TurretRing` position (turrets are often set forward) on the sheet.

## 3. Sockets

Common §6 applies. Wheeled additions:

| Socket | Parent | Required |
|---|---|---|
| `Socket_Dismount_01 …` | chassis, on the ground (y = 0) just outside each exit, +Z pointing away from the vehicle | yes, one per exit |
| `Socket_Crew_Troop_01 …` | chassis, at each roof troop hatch opening | yes, per troop hatch |
| `Socket_Launcher_ATGM_01 …` | the launcher, at the tube mouth | if fitted |

## 4. Running-gear damage (the simulation's "Tracks" module)

On a wheeled vehicle the running-gear module shows as a destroyed front wheel on each side:
- `Damage_Wheel_L_01`: a sibling of `Wheel_L_01` under the same parent (the `Steer_L_01` pivot if the axle steers); a shredded tyre on a bent rim, sitting low;
- `Damage_Wheel_R_01`: the mirror.

Both sides are required, at LOD0 and LOD1. This mapping is provisional until the first wheeled chassis is admitted. If that phase defines a wheeled mobility module differently, TTE updates this section.

## 5. Dimensions

**No wheeled chassis row exists.** Build to the vehicle's **published real dimensions**, give the source on the model sheet, and report the three measures (Common §3) in `DELIVERY.md`. Width is measured over the tyres.

| Measure | Family range (sanity) | Example (published) |
|---|---|---|
| Hull length | 4.5–8.0 m | BTR-80 about 7.7 m; Stryker about 7.0 m |
| Width over tyres | 2.2–3.1 m | BTR-80 about 2.9 m |
| Roof height (turret armour, or hull roof if no turret or RWS only) | 1.8–3.0 m | BTR-80 about 2.4 m |

## 6. Budgets

| LOD | Triangles | Materials |
|---|---|---|
| LOD0 | ≤ 16,000 | ≤ 3 |
| LOD1 | ≤ 6,500 | ≤ 2 |
| LOD2 | ≤ 2,500 | 1 |
| LOD3 | ≤ 700 | 1 |
| Wreck LOD0 / LOD2 | ≤ 10,000 / ≤ 1,800 | ≤ 2 / 1 |

Wheels are a large share of a wheeled vehicle's triangles. Keep each wheel at LOD0 modest (a few hundred triangles); at LOD2 and below, merge the wheels into one mesh per side.

## 7. Silhouette features (kept at LOD2 and LOD3)

- the axle count and wheel spacing (4×4, 6×6, 8×8 must read);
- the hull shape (boat-shaped hull, high flat sides, sloped glacis);
- the turret or RWS and its weapon length;
- side doors or rear ramp shape.

What must read at range: **wheeled vs tracked**, and **turret vs RWS**.

## 8. Generic class model: `GenericWheeled`

Shown for enemy contacts known only as a wheeled armoured vehicle. **Deferred:** do not start until TTE asks. When asked, it follows the pattern of `GenericIFV` (tracked IFV/APC spec §9) with four axles of plain wheels instead of tracks, a small turret, LOD2 ≤ 2,500 and LOD3 ≤ 700 triangles, one material, and no real-vehicle features.

## 9. Shared vehicles and markings

As tracked IFV/APC §8: one model, a `Marking_*` set per faction on the sheet.

## 10. Playable path (Common §12)

| Item | Wheeled status (2026-11-19) |
|---|---|
| Chassis (T2) | **none.** No wheeled vehicle in the current set; the phase that fields the first one adds the wheeled chassis |
| Variant (T3) | none |
| Binding (T4) | possible once a variant exists |
| Contact display | waits on a TTE presentation change |

A wheeled model delivered now waits until a wheeled vehicle is planned into a milestone.

## 11. Check sheet (Common §11, wheeled values)

- **I1:** the §1 tree; `Steer_*` on the steered axles the sheet lists; the exits the sheet lists.
- **I5:** published dimensions with a source on the sheet, inside the §5 ranges (no chassis row yet; recorded as such).
- **I6:** the §2 pitch range, or the sheet's limits; also `Steer_*` pivots at the wheel centres, yaw about local Y.
- **I7:** Common §6, plus `Socket_Dismount_*`, `Socket_Crew_Troop_*`, and `Socket_Launcher_ATGM_*` if fitted.
- **I8:** the §6 budgets.
- **I11:** the §7 features; the axle count reads at 400 m.
