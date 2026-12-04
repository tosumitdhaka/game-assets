# TTE External Production Spec — Combat SFX, Crew Voiceover & Adaptive Music (`GAP-A3`)

**Document ID:** `TTE-AUDIO-PROD-v1.0`  
**Date:** `2026-12-03`  
**Target Engine:** Unity `6000.6.0f1` (`BattleAudioBank` / `BattleAudioPresenter`, `44.1 kHz` / `48 kHz` mixer)  
**Purpose:** **Self-contained handoff specification** for external sound-design, voiceover, and music production agents/studios. An external audio producer needs **only this file** to deliver compliant, loudness-calibrated `.wav` / `.ogg` packages into `E:\Projects\tte-art-staging\<PackageKey>\`.

---

## 0. Delivery Rules, Mastering Standards & Licensing Gate

### 0.1 Delivery Boundary & Folder Structure
Deliver three self-contained packages under `E:\Projects\tte-art-staging\`:
1. **`Audio_CombatSfx01/`** — All 3D weapons, impacts, explosions, vehicles, drones, destruction, and 2D UI/radio stings.
2. **`Audio_CrewVoice01/`** — Tactical radio voice callouts (Calm + Under-Fire stress tiers) + `voice_manifest.json` (subtitles & metadata).
3. **`Audio_MusicStems01/`** — Briefing, Deployment, Low-Intensity Recon, High-Intensity Combat loops, and Victory/Defeat stings.

Every package root MUST include:
- **`PROVENANCE.md`:** Source library / recording / synthesis provenance, `aiToolUsed` honest disclosure, proof of **unrestricted commercial game distribution rights** (royalty-free / CC0 / custom original / Owner-licensed commercial library such as Sonniss GDC / BOOM / Pro Sound Effects—**never** ripped game/film audio or non-commercial CC-NC), and SHA-256 hashes of every file.
- **`DELIVERY.md`:** File list, exact durations, peak (`dBTP`), integrated/short-term `LUFS`, sample rate, channel count, and loop zero-crossing verification.

### 0.2 Technical Format & Loudness Calibration
TTE's `BattleAudioPresenter` applies runtime **speed-of-sound delay** (`343 m/s` beyond `40 m`), **custom 3D distance rolloff (`0` at `600 m`)**, **per-source distance low-pass filtering (`22 kHz` close → muffled low rumble at `450 m`)**, and **explosion/radio sidechain ducking**. Therefore, source files MUST be mastered **clean and un-clipped** without baked extreme distance muffling (except dedicated `_DistTail` layers):

| Category | Format | Sample Rate | Channels | Peak Ceiling | Target Loudness & Envelope Rule |
| :--- | :--- | :---: | :---: | :---: | :--- |
| **3D One-Shot Combat SFX** (`SFX_*`) | `.wav` (`16-bit` PCM) | `48,000 Hz` (or `44,100 Hz` uniform) | **Mono (`1 ch`)** | `-1.0 dBTP` | Punchy transient within **first `5 ms`** (zero leading silence!); clean fade-out to `-80 dBFS` at tail end (`0` DC offset). |
| **3D Continuous Loops** (`LOOP_*`) | `.wav` (`16-bit` PCM) or `.ogg` (`q8`) | `48,000 Hz` | **Mono (`1 ch`)** | `-3.0 dBTP` | `-20 LUFS` integrated; **bit-seamless zero-crossing loop** (`0` click at wrap-around; steady pitch/RPM). |
| **2D Ambience & UI** (`AMB_*`, `UI_*`) | `.ogg` (`q8` amb) / `.wav` (UI) | `48,000 Hz` | **Stereo (`2 ch`)** | `-2.0 dBTP` | Ambience `-26 LUFS` seamless loop; UI short `< 180 ms` crisp tactile click/tick. |
| **Radio Crew Voice** (`VO_*`) | `.ogg` (`q7`) or `.wav` (`16-bit`) | `48,000 Hz` | **Mono (`1 ch`)** | `-1.5 dBTP` | **`-16.0 LUFS ± 1.0 LU`** integrated after radio bandpass + light limiter so every callout cuts cleanly over gunfire. |
| **Adaptive Music** (`MUS_*`) | `.ogg` (`q8`) | `48,000 Hz` | **Stereo (`2 ch`)** | `-1.5 dBTP` | **`-18.0 LUFS ± 1.0 LU`** integrated; sample-exact bar loop boundaries (embed tempo BPM & bar count in filename/metadata). |

> **Hard Ban:** Do **not** deliver bare mathematical `sin`/`tanh`/white-noise test tones. Combat SFX must have authentic multi-layered acoustic character (mechanical metal transient + propellant crack + low-end chest thump + natural exterior air decay).

---

## 1. Package 1: `Audio_CombatSfx01/` — 3D Combat, Vehicle & UI SFX Manifest

Filenames map directly to TTE's `BattleAudioBank` (`AudioCueId`) plus Vertical-Slice extensions (`VS-5a`). Provide the exact variation count (`_01`, `_02`, …) with subtle natural timbral variation (not just pitch-shifted clones; TTE already randomizes pitch `±4–6%` at runtime).

### 1.1 Direct `BattleAudioBank` (`AudioCueId` `0`–`21`) Core Cues
| `AudioCueId` | File Prefix (`Waves/` or `Loops/`) | Vars | Ch | Len (`s`) | Acoustic Direction & Layering Spec |
| :--- | :--- | :---: | :---: | :---: | :--- |
| `0: CannonHeavy` | `SFX_CannonHeavy_01..04.wav` | `4` | Mono | `2.2–3.0` | **120/125 mm smoothbore MBT gun:** violent supersonic muzzle crack (`0–30 ms`), `70–110 Hz` chest punch, metallic breech ring, rolling open-air exterior slapback tail. |
| `1: Autocannon30mm` | `SFX_Autocannon30mm_01..04.wav` | `4` | Mono | `0.45–0.7` | **Single 30 mm BMP-2 / 2A42 / Bushmaster round:** heavy mechanical *THUMP-CLACK* (`~140 Hz` thump + sharp `2.5 kHz` bolt clatter) cleanly retriggerable at `5–9 Hz`. |
| `2: CoaxMg` | `SFX_CoaxMg_01..05.wav` | `5` | Mono | `0.35–0.6` | **7.62 mm PKT / MAG short 3–4 round burst:** crisp supersonic snap + tight cyclic chatter, distinct from 30 mm thump. |
| `3: AtgmLaunch` | `SFX_AtgmLaunch_01..03.wav` | `3` | Mono | `1.6–2.2` | **Konkurs / Kornet / Spike launch:** sharp booster pop + hollow tube thump + `1.2 s` receding solid-rocket hiss/wire whine. |
| `4: ImpactPenetrate` | `SFX_ImpactPenetrate_01..04.wav` | `4` | Mono | `0.9–1.4` | **APFSDS / HEAT armor perforation:** brutal heavy steel punch (`90–180 Hz`), high-energy metallic shear tear, internal spall rattle. |
| `5: ImpactRicochet` | `SFX_ImpactRicochet_01..04.wav` | `4` | Mono | `1.1–1.7` | **Glancing armor deflection:** ringing steel clang + iconic descending supersonic spinning ricochet whine (*pew-whirrrr*). |
| `6: ImpactTerrain` | `SFX_ImpactTerrain_01..05.wav` | `5` | Mono | `0.8–1.3` | **Shell/heavy round hitting dirt & rock:** dry earth thud + gravel/clod scatter shower (no hollow metallic ring). |
| `7: ExplosionMajor` | `SFX_ExplosionMajor_01..04.wav` | `4` | Mono | `3.2–4.5` | **Catastrophic vehicle ammo cook-off / 155 mm HE:** deep sub-bass (`40–80 Hz`) shockwave, tearing steel hull rupture, secondary shrapnel rain, long valley roll. |
| `8: ExplosionModule` | `SFX_ExplosionModule_01..04.wav` | `4` | Mono | `1.8–2.5` | **Medium HE / mortar / RPG detonation / track blow:** tight concussive blast + dirt/metal debris scatter. |
| `9: SmokePop` | `SFX_SmokePop_01..03.wav` | `3` | Mono | `1.2–1.6` | **81 mm vehicle smoke discharger salvo:** `2–3` rapid hollow *thump-pops* + pressurized phosphorus/smoke hiss. |
| `10: FireCrackle` | `LOOP_FireCrackle_01.wav` | `1` | Mono | `8.0–12.0` | **Burning tank wreck / structure fire (seamless loop):** roaring oil/diesel flame draft + popping metal/ammunition crackle. |
| `11: DieselEngine` | `LOOP_DieselEngine_Heavy_01.wav` | `1` | Mono | `6.0–10.0` | **1,000–1,500 hp V12 turbo-diesel MBT loop (seamless):** steady mid-load throaty diesel growl + subtle turbo whistle (cleanly pitch-scalable `0.8×–1.35×` with vehicle speed). |
| `12: TrackClatter` | `LOOP_TrackClatter_Steel_01.wav` | `1` | Mono | `5.0–8.0` | **Heavy steel tank tracks (seamless):** rhythmic sprocket/link metallic clank + road-wheel squeak (`0` engine bass so it layers cleanly with `DieselEngine`). |
| `13: FpvBuzz` | `LOOP_DroneBuzz_FPV_01.wav` | `1` | Mono | `4.0–6.0` | **Loaded tactical FPV quadcopter (seamless):** menacing `280–650 Hz` high-RPM brushless prop whine (unmistakable battlefield threat cue). |
| `14: TheaterWind` | `AMB_TheaterWind_PlainsRidge_01.ogg` | `1` | Stereo | `25.0–40.0` | **Open frontier battlefield air bed (seamless):** dry wind across scrub/ridges, subtle distant air movement, zero birds/music/gunfire. |
| `15: UiClick` | `UI_Click_Tactical_01..02.wav` | `2` | Stereo | `0.04–0.08` | Crisp mechanical military switch/button micro-click (subtle, non-fatiguing). |
| `16: OrderAccepted` | `UI_RadioAck_Beep_01..02.wav` | `2` | Stereo | `0.12–0.20` | Subtle encrypted tactical net PTT double-chirp confirmation. |
| `17: OrderRejected` | `UI_OrderRefused_LowTone_01.wav` | `1` | Stereo | `0.18–0.25` | Grounded low muted double-pulse refusal cue (never arcade buzzer). |
| `18: ContactNew` | `UI_ContactSpotted_Ping_01..02.wav` | `2` | Stereo | `0.25–0.40` | Tense, understated sonar/radar tactical threat tick. |
| `19: RadioLost` | `UI_RadioStatic_Drop_01.wav` | `1` | Stereo | `0.35–0.50` | Brief VHF squelch tear + carrier drop tone. |
| `20: RadioRestored` | `UI_RadioStatic_LinkUp_01.wav` | `1` | Stereo | `0.25–0.40` | Crisp VHF squelch lock + link-ready tone. |
| `21: MissionEnd` | `UI_MissionEnd_DrumHit_01.wav` | `1` | Stereo | `2.0–3.0` | Deep resonant military percussion hit + brass swell transition into debrief. |

### 1.2 Extended Combined-Arms & Urban Destruction SFX (`VS-2` / `VS-3` / `VS-5`)
| File Prefix | Vars | Ch | Len (`s`) | Acoustic Spec |
| :--- | :---: | :---: | :---: | :--- |
| `SFX_CannonHeavy_DistTail_01..03.wav` | `3` | Mono | `3.0–4.2` | Distant (`250–600 m`) rolling canyon/plains thunder tail crossfaded by range. |
| `SFX_InfantryRifle_Shot_01..05.wav` | `5` | Mono | `0.4–0.7` | Crisp 5.56 / 7.62 mm single/double tap crack. |
| `SFX_InfantryRpg_Fire_01..03.wav` | `3` | Mono | `1.1–1.5` | Punchy recoilless RPG-7/Carl-Gustaf bark + backblast whoosh. |
| `SFX_Mortar81mm_Thump_01..03.wav` | `3` | Mono | `0.9–1.3` | Hollow metallic baseplate tube *THOOMP*. |
| `SFX_Artillery_IncomingWhistle_01..04.wav` | `4` | Mono | `1.2–1.8` | Terrifying descending shell air-shear scream (`1.2 s` before HE impact). |
| `SFX_BulletSnap_Supersonic_01..05.wav` | `5` | Mono | `0.15–0.30` | Close-camera near-miss whip-crack (`suppression` visceral feedback). |
| `SFX_Building_WallBreach_01..03.wav` | `3` | Mono | `1.8–2.6` | Masonry/brick/concrete wall shattering + falling rubble chunks. |
| `SFX_Building_Collapse_01..02.wav` | `2` | Mono | `3.5–5.0` | Multi-storey structural groan, concrete slab pancake, heavy dust rumble. |
| `LOOP_WheeledEngine_8x8_01.wav` | `1` | Mono | `6.0–8.0` | Modern 6-cylinder APC diesel + heavy off-road tire tread hum (seamless). |
| `LOOP_ReconUav_PistonProp_01.wav` | `1` | Mono | `5.0–7.0` | High-altitude small 2-stroke UAV pusher-propeller drone (seamless). |

---

## 2. Package 2: `Audio_CrewVoice01/` — Tactical Crew & Command Radio Voiceover

### 2.1 Voice Direction, Authenticity & Processing
- **Tone:** Grounded, disciplined professional soldiers (*WARNO* / *Syrian Warfare* / *Squad* / *GHPC*). Concise military brevity (`0.8 s – 2.4 s` per clip). **Zero** cartoon accents, **zero** jokes/quips, **zero** movie-trailer shouting on routine orders.
- **Voice Roles (`4` distinct voices for Force A in the Vertical Slice):**
  1. **`TankCmdr`** — Veteran armor commander (deep, composed under pressure).
  2. **`IfvReconCmdr`** — Mechanized IFV / 8×8 commander (crisp, rapid cadence).
  3. **`SquadLead`** — Infantry section leader (gritty, urgent when suppressed).
  4. **`FireSupportNet`** — Off-map artillery / tactical TOC dispatcher (calm, procedural radio cadence).
- **DSP Chain Applied to Delivered `_Radio` Files:**
  - Pre-clip `12 ms` VHF push-to-talk (PTT) click → voice processed through `320 Hz – 3,400 Hz` tactical radio bandpass + subtle asymmetric solid-state drive + gentle `-16 LUFS` compression → post-clip `18 ms` squelch tail. *(Also archive unprocessed dry masters in `DryMasters/` if generated from TTS/recording, or deliver clean `_Radio` clips ready for runtime.)*
- **Stress States:** Deliver **`Calm`** (`Steady`) and **`Stressed`** (`Shaken` / `Pinned` / taking casualties—tighter breath, raised urgency, optional faint background cab/battle bleed `< -32 dBFS`) where marked below.

### 2.2 Voice Line Table (`VO_<Role>_<Event>_<Calm|Stressed>_01..03.ogg`)
Deliver **3 variations** per row per applicable role (`voice_manifest.json` maps exact file → `role`, `eventKey`, `stress`, `subtitleText`, `durationSec`):

| `eventKey` | Roles | Stress Tiers | Example Authentic Brevity Lines (Vary Naturally Across `01..03`) |
| :--- | :--- | :---: | :--- |
| `SelectReady` | `TankCmdr`, `IfvReconCmdr`, `SquadLead` | `Calm`, `Stressed` | *"Armor two, listening."* / *"Section ready, send it."* / *(Stressed)* *"Still operational—send orders!"* |
| `MoveOrder` | `TankCmdr`, `IfvReconCmdr`, `SquadLead` | `Calm`, `Stressed` | *"Moving out."* / *"Driver, advance to mark."* / *(Stressed)* *"Displacing under fire!"* |
| `ReverseOrder` | `TankCmdr`, `IfvReconCmdr` | `Calm`, `Stressed` | *"Driver, reverse—keep front armor on threat."* / *"Backing into defilade!"* |
| `AttackTarget` | `TankCmdr`, `IfvReconCmdr`, `SquadLead` | `Calm`, `Stressed` | *"Gunner, armor—load sabot, engage!"* / *"Target acquired, opening fire."* |
| `GarrisonEnter` | `SquadLead` | `Calm`, `Stressed` | *"Occupying the structure—taking windows!"* / *"Inside! Clearing firing ports!"* |
| `EmbarkDismount` | `IfvReconCmdr`, `SquadLead` | `Calm`, `Stressed` | *"Infantry dismounting—ramp down!"* / *"Mounting up, move!"* |
| `ContactSpotted` | `TankCmdr`, `IfvReconCmdr`, `SquadLead` | `Calm` | *"Contact—hostile armor, bearing front!"* / *"Enemy infantry spotted in cover!"* |
| `TargetDestroyed` | `TankCmdr`, `IfvReconCmdr`, `SquadLead` | `Calm` | *"Target destroyed—cease fire."* / *"Good hit, enemy vehicle burning."* |
| `NoPenetration` | `TankCmdr`, `IfvReconCmdr`, `SquadLead` | `Stressed` | *"No penetration—shot bounced off frontal!"* / *"Round deflected—need flank angle!"* |
| `ModuleDamaged` | `TankCmdr`, `IfvReconCmdr` | `Stressed` | *"We're hit—track's blown, immobilized!"* / *"Optics damaged—switching backup sight!"* |
| `PinnedCasualty` | `SquadLead` | `Stressed` | *"Pinned down! Taking heavy fire—man down!"* / *"Can't move—need smoke or suppression!"* |
| `BailOut` | `TankCmdr`, `IfvReconCmdr` | `Stressed` | *"Compartment's on fire—bail out, bail out!"* |
| `ArtilleryInbound` | `FireSupportNet` | `Calm` | *"Fire mission received—battery firing, splash in five seconds."* |
| `FpvDroneAlert` | `SquadLead`, `IfvReconCmdr` | `Stressed` | *"FPV drone overhead—take cover!"* |

---

## 3. Package 3: `Audio_MusicStems01/` — Grounded Tactical Score

### 3.1 Musical Aesthetic & Reference Touchstones
- **References:** *Syrian Warfare*, *Homeworld: Deserts of Kharak*, *Sicario* (Jóhann Jóhannsson), *World in Conflict* (restrained ambient tension).
- **Instrumentation:** Deep bowed cello/contrabass pulses, muted low brass swells, dry taut military frame-drum / tabla-inspired low pulse, subtle cold analog synth sub-bass, sparse metallic/desert air textures.
- **Strictly Avoid:** Upbeat heroic Hollywood fanfares, electric rock guitars, EDM/dubstep drops, busy high-frequency melodies that clash with `300–3,400 Hz` radio callouts! Keep the `800 Hz – 3.5 kHz` vocal midrange spacious so crew radio chatter stays 100% intelligible.

### 3.2 Stem & Cue Manifest (`.ogg` Vorbis `q8`, `48 kHz` Stereo, `-18 LUFS`)
| File Name | Loop? | Target Length | Tempo / Feel | Game State Consumer |
| :--- | :---: | :---: | :--- | :--- |
| `MUS_Menu_Briefing_Loop.ogg` | **Yes** (sample-exact bar wrap) | `2:00 – 2:45` | `72 BPM`, brooding intelligence-room tension | Main launcher, mission briefing & intel map |
| `MUS_Deploy_Preparation_Loop.ogg` | **Yes** | `1:30 – 2:00` | `84 BPM`, measured pre-battle pulse | Pre-battle Deployment Point (DP) setup phase |
| `MUS_Battle_ReconLow_Loop.ogg` | **Yes** | `2:30 – 3:15` | `84 BPM`, sparse atmospheric suspense | Active battle while no friendly unit is in heavy contact |
| `MUS_Battle_CombatHigh_Loop.ogg` | **Yes** | `2:15 – 3:00` | `108 BPM`, driving low-end tactical urgency | Triggered on active armor/compound engagement; crossfades out `20 s` after contact ends |
| `MUS_Sting_Victory.ogg` | No (clean tail decay) | `0:14 – 0:20` | Solemn, earned resolve (not arcade fanfare) | Victory debrief modal |
| `MUS_Sting_Defeat.ogg` | No (clean tail decay) | `0:14 – 0:20` | Somber low brass & distant sub decay | Defeat debrief modal |

---

## 4. Pre-Delivery QA Checklist (Audio Producer Must Verify)

1. `PROVENANCE.md` confirms commercial distribution rights + SHA-256 hashes for every `.wav` / `.ogg` / `.json` file.
2. Zero clipping (`max true peak ≤ -1.0 dBTP`); integrated LUFS within `±1.0 LU` of §0.2 targets.
3. All `SFX_*` one-shots start within `5 ms` (`0` dead air before weapon/impact transient).
4. All `LOOP_*`, `AMB_*`, and `MUS_*_Loop` files tested across `3` consecutive back-to-back loop wraps with **zero audible click, pop, or gap**.
5. All `3D` (`SFX_*`, `LOOP_*`) files verified **1-channel Mono**; all `2D` (`UI_*`, `AMB_*`, `MUS_*`) verified **2-channel Stereo**.
6. `voice_manifest.json` validates cleanly (`utf-8` JSON) and every referenced `VO_*` audio file exists on disk and matches its `subtitleText` word-for-word.
