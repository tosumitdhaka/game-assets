# DELIVERY — Map_VS01_FrontierSector

- **Package Key:** `Map_VS01_FrontierSector` (includes `TerrainLayers_Frontier01/`)
- **Spec:** `TTE-ART-PROD-v1.0` §4 (`GAP-A4`)
- **Date:** 2026-12-03
- **Heightmap:** `VS01_Heightmap_2049.raw` (`2049x2049`, `uint16` little-endian, `0.0–140.0 m`, actual `6.18–98.56 m`)
- **Slope Verification:** Village building pads max slope `0.00°` (< 2°), Switchback P95 slope `2.66°` (≤ 18° wheeled), Escarpment cliffs max `71.93°` (> 38° impassable).
- **Splatmaps:** `VS01_Splat0.png` + `VS01_Splat1.png` (`2048x2048` RGBA8 Linear, verified exact pixel weight sum = `1.000`).
- **PBR Terrain Layers:** 5 seamless `2048x2048` sets (`BaseColor` sRGB 45–205, `Normal` 16-bit OpenGL `+Y`, `Mask` URP Linear RGBA8).
