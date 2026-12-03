# MODEL_SHEET — Drones_TacticalPack01

## 1. UAV_Recon_FixedWing
- **Archetype:** Twin-boom tactical ISR UAV (Searcher / Orlan / Heron-lite class)
- **Dimensions:** `2.40 m (L) x 3.80 m (W) x 0.55 m (H)`
- **Hierarchy:** `UAV_Recon_FixedWing` -> `Fuselage`, `Propeller_Pivot` (+Z spin), `Gimbal_Camera_Pivot` -> `Socket_Sensor`; Wreck: `UAV_Recon_FixedWing_Wreck.fbx`
- **Textures:** `UAV_Recon_FixedWing_{BaseColor,Normal,Mask}.png` (`1024x1024`, 16-bit OpenGL `+Y` Normal, URP Mask)

## 2. UAV_Strike_FPVQuad
- **Archetype:** 7-10 inch tactical FPV strike quadcopter with under-slung PG-7V / HEAT warhead
- **Dimensions:** `0.55 m (L) x 0.55 m (W) x 0.24 m (H)`
- **Hierarchy:** `UAV_Strike_FPVQuad` -> `Frame_Warhead`, `Rotor_FL`, `Rotor_FR`, `Rotor_RL`, `Rotor_RR` (+Y spin)
- **Textures:** `UAV_Strike_FPVQuad_{BaseColor,Normal,Mask}.png` (`1024x1024`, 16-bit OpenGL `+Y` Normal, URP Mask)
