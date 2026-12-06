using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class TteAssetValidator
{
    /// <summary>
    /// Default hard-gate tolerance (in meters) for ground-contact minY per
    /// requirements/art_environment_and_2d_production_spec.md (Y = 0.00 m +/- 0.01 m).
    /// May be overridden at runtime via the TTE_GROUND_CONTACT_TOLERANCE_M environment variable.
    /// </summary>
    public const float DefaultGroundContactToleranceMeters = 0.01f;

    /// <summary>Expected sample rate (Hz) for all TTE audio assets.</summary>
    public const int ExpectedAudioSampleRate = 48000;

    /// <summary>Expected terrain heightmap resolution (2049x2049, 16-bit unsigned little-endian).</summary>
    public const int ExpectedHeightmapDimension = 2049;
    public const long ExpectedHeightmapBytes = (long)ExpectedHeightmapDimension * ExpectedHeightmapDimension * 2L;

    [Serializable]
    private class AssetCheckResult
    {
        public string path;
        public string type;
        public bool passed;
        public List<string> errors = new List<string>();
        public List<string> warnings = new List<string>();
        public int triangleCount;
        public int materialCount;
        public int socketCount;
        public float minY;
        public int sampleRate;
        public int channels;
        public float durationSeconds;
        public long byteSize;
        public int width;
        public int height;
    }

    [Serializable]
    private class ValidationReport
    {
        public string unityVersion;
        public string timestampUtc;
        public float groundContactToleranceMeters;
        public int totalAssets;
        public int passedAssets;
        public int failedAssets;
        public List<AssetCheckResult> results = new List<AssetCheckResult>();
    }

    private static float GetGroundContactToleranceMeters()
    {
        string envVal = Environment.GetEnvironmentVariable("TTE_GROUND_CONTACT_TOLERANCE_M");
        if (!string.IsNullOrWhiteSpace(envVal) &&
            float.TryParse(envVal, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed) &&
            parsed > 0f)
        {
            return parsed;
        }
        return DefaultGroundContactToleranceMeters;
    }

    public static void RunAll()
    {
        float groundTolerance = GetGroundContactToleranceMeters();
        var report = new ValidationReport
        {
            unityVersion = Application.unityVersion,
            timestampUtc = DateTime.UtcNow.ToString("o"),
            groundContactToleranceMeters = groundTolerance
        };

        string[] fbxGuids = AssetDatabase.FindAssets("t:Model", new[] { "Assets/Content" });
        foreach (string guid in fbxGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) continue;
            report.results.Add(ValidateModel(path, groundTolerance));
        }

        string[] texGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Content" });
        foreach (string guid in texGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
            report.results.Add(ValidateTexture(path));
        }

        string[] audioGuids = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Content" });
        foreach (string guid in audioGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            report.results.Add(ValidateAudio(path));
        }

        ValidateRawHeightmaps(report);
        ValidateUiSvgPresence(report);

        report.totalAssets = report.results.Count;
        report.passedAssets = report.results.Count(r => r.passed);
        report.failedAssets = report.results.Count(r => !r.passed);

        string outPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "unity_validation_report.json");
        File.WriteAllText(outPath, JsonUtility.ToJson(report, true));
        Debug.Log($"[TteAssetValidator] Checked {report.totalAssets} assets: {report.passedAssets} passed, {report.failedAssets} failed. Report: {outPath}");

        EditorApplication.Exit(report.failedAssets > 0 ? 1 : 0);
    }

    private static AssetCheckResult ValidateModel(string path, float groundTolerance)
    {
        var res = new AssetCheckResult { path = path, type = "FBX", passed = true };
        var importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null)
        {
            res.passed = false;
            res.errors.Add("ModelImporter is null.");
            return res;
        }

        bool isInfantryRig = path.Contains("Infantry_") && !path.Contains("Animations_");
        bool isAnimClip = path.Contains("Animations_");

        if (isInfantryRig && importer.animationType != ModelImporterAnimationType.Human)
        {
            importer.animationType = ModelImporterAnimationType.Human;
            importer.SaveAndReimport();
        }

        var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (root == null)
        {
            res.passed = false;
            res.errors.Add("Failed to load GameObject from FBX.");
            return res;
        }

        if (root.transform.localPosition.magnitude > 0.001f)
            res.errors.Add($"Root localPosition not zero: {root.transform.localPosition}");
        if (Quaternion.Angle(root.transform.localRotation, Quaternion.identity) > 0.1f)
            res.errors.Add($"Root localRotation not identity: {root.transform.localRotation.eulerAngles}");
        if (Vector3.Distance(root.transform.localScale, Vector3.one) > 0.001f)
            res.errors.Add($"Root localScale not (1,1,1): {root.transform.localScale}");

        var meshFilters = root.GetComponentsInChildren<MeshFilter>(true);
        var skinned = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var materials = new HashSet<Material>();
        Bounds? combined = null;

        foreach (var mf in meshFilters)
        {
            if (mf.sharedMesh == null) continue;
            res.triangleCount += mf.sharedMesh.triangles.Length / 3;
            var mr = mf.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                foreach (var m in mr.sharedMaterials) if (m != null) materials.Add(m);
                combined = combined.HasValue ? Encapsulate(combined.Value, mr.bounds) : mr.bounds;
            }
        }
        foreach (var smr in skinned)
        {
            if (smr.sharedMesh == null) continue;
            res.triangleCount += smr.sharedMesh.triangles.Length / 3;
            foreach (var m in smr.sharedMaterials) if (m != null) materials.Add(m);
            combined = combined.HasValue ? Encapsulate(combined.Value, smr.bounds) : smr.bounds;
        }
        res.materialCount = materials.Count;

        if (combined.HasValue)
        {
            res.minY = combined.Value.min.y;
            if (!isAnimClip && !path.Contains("Weapons_") && Mathf.Abs(res.minY) > groundTolerance)
            {
                res.errors.Add(
                    $"Ground contact minY={res.minY:F4}m exceeds hard gate 0.00m +/- {groundTolerance:F2}m."
                );
            }
        }

        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name.StartsWith("Socket_", StringComparison.Ordinal))
                res.socketCount++;
        }

        if (isInfantryRig)
        {
            var avatar = AssetDatabase.LoadAssetAtPath<Avatar>(path);
            if (avatar == null || !avatar.isValid || !avatar.isHuman)
                res.errors.Add("Unity Humanoid Avatar mapping invalid or not Humanoid.");
        }

        if (isAnimClip)
        {
            var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .Where(c => !c.name.StartsWith("__preview__")).ToList();
            if (clips.Count == 0)
                res.errors.Add("No AnimationClip found in animation FBX.");
        }

        res.passed = res.errors.Count == 0;
        return res;
    }

    private static AssetCheckResult ValidateTexture(string path)
    {
        var res = new AssetCheckResult { path = path, type = "PNG", passed = true };
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (tex == null)
        {
            res.passed = false;
            res.errors.Add("Failed to load Texture2D.");
            return res;
        }

        res.width = tex.width;
        res.height = tex.height;
        if (tex.width <= 0 || tex.height <= 0)
            res.errors.Add("Invalid texture dimensions.");

        bool isNormalMap = path.EndsWith("_Normal.png", StringComparison.OrdinalIgnoreCase);
        bool isMaskMap = path.EndsWith("_Mask.png", StringComparison.OrdinalIgnoreCase);

        if (isNormalMap || isMaskMap)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                if (isNormalMap && importer.textureType != TextureImporterType.NormalMap)
                    res.warnings.Add("Normal map TextureImporter.textureType is not NormalMap (expected for runtime import).");
                if (isMaskMap && importer.sRGBTexture)
                    res.warnings.Add("URP _Mask.png TextureImporter.sRGBTexture is true (should be linear/false at runtime).");
            }

            ValidateUrpTextureChannels(path, isNormalMap, isMaskMap, res);
        }

        res.passed = res.errors.Count == 0;
        return res;
    }

    private static void ValidateUrpTextureChannels(string assetPath, bool isNormalMap, bool isMaskMap, AssetCheckResult res)
    {
        string fullPath = Path.GetFullPath(assetPath);
        if (!File.Exists(fullPath))
        {
            res.errors.Add("Texture file missing on disk for channel sanity inspection.");
            return;
        }

        Texture2D probe = null;
        try
        {
            byte[] pngBytes = File.ReadAllBytes(fullPath);
            probe = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
            if (!ImageConversion.LoadImage(probe, pngBytes, false))
            {
                res.errors.Add("Failed to decode PNG bytes for URP channel sanity check.");
                return;
            }

            Color32[] pixels = probe.GetPixels32();
            if (pixels == null || pixels.Length == 0)
            {
                res.errors.Add("Decoded PNG contains no pixel data.");
                return;
            }

            // Sample up to 65,536 evenly spaced pixels for fast headless validation.
            int step = Math.Max(1, pixels.Length / 65536);
            long count = 0;
            double sumR = 0, sumG = 0, sumB = 0, sumA = 0;
            byte maxG = 0, maxB = 0;

            for (int i = 0; i < pixels.Length; i += step)
            {
                Color32 p = pixels[i];
                sumR += p.r / 255.0;
                sumG += p.g / 255.0;
                sumB += p.b / 255.0;
                sumA += p.a / 255.0;
                if (p.g > maxG) maxG = p.g;
                if (p.b > maxB) maxB = p.b;
                count++;
            }

            double meanR = sumR / count;
            double meanG = sumG / count;
            double meanB = sumB / count;
            double meanA = sumA / count;

            if (isNormalMap)
            {
                // Tangent-space OpenGL (+Y) normal map must point outward (blue Z > 0.5).
                if (meanB < 0.50)
                {
                    res.errors.Add(
                        $"Normal map mean B={meanB:F3} < 0.50 (expected tangent-space +Z normal map)."
                    );
                }
                if (meanR < 0.15 || meanR > 0.85 || meanG < 0.15 || meanG > 0.85)
                {
                    res.warnings.Add(
                        $"Normal map mean RG=({meanR:F3}, {meanG:F3}) is heavily biased away from neutral 0.50."
                    );
                }
            }
            else if (isMaskMap)
            {
                // URP Lit Mask: R=Metallic, G=Ambient Occlusion, B=Detail Mask (0), A=Smoothness.
                if (maxG == 0)
                    res.errors.Add("URP _Mask.png green channel (Ambient Occlusion) is completely black (0).");
                if (meanB > 0.05)
                {
                    res.warnings.Add(
                        $"URP _Mask.png blue channel (Detail Mask) mean={meanB:F3} (spec target B=0)."
                    );
                }
                if (meanA < 0.01)
                    res.warnings.Add("URP _Mask.png alpha channel (Smoothness) mean is near 0.");
            }
        }
        catch (Exception ex)
        {
            res.errors.Add($"Exception during URP texture channel check: {ex.Message}");
        }
        finally
        {
            if (probe != null)
                UnityEngine.Object.DestroyImmediate(probe);
        }
    }

    private static AssetCheckResult ValidateAudio(string path)
    {
        string ext = Path.GetExtension(path).TrimStart('.').ToUpperInvariant();
        var res = new AssetCheckResult { path = path, type = ext, passed = true };

        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        if (clip == null)
        {
            res.passed = false;
            res.errors.Add("Failed to load AudioClip.");
            return res;
        }

        res.sampleRate = clip.frequency;
        res.channels = clip.channels;
        res.durationSeconds = clip.length;

        if (clip.samples <= 0 || clip.length <= 0f)
            res.errors.Add("AudioClip is empty (samples <= 0 or length <= 0).");

        if (clip.frequency != ExpectedAudioSampleRate)
        {
            res.errors.Add(
                $"AudioClip sample rate is {clip.frequency} Hz (spec requires {ExpectedAudioSampleRate} Hz)."
            );
        }

        if (clip.channels < 1 || clip.channels > 2)
        {
            res.errors.Add($"AudioClip channel count is {clip.channels} (expected 1 mono or 2 stereo).");
        }
        else
        {
            // Convention check: 3D SFX/Loops/Voice are Mono (1 ch); 2D Ambience/UI/Music are Stereo (2 ch).
            bool expectsMono = path.Contains("/Waves/") || path.Contains("/Loops/") || path.Contains("Audio_CrewVoice");
            bool expectsStereo = path.Contains("/Ambience/") || path.Contains("/UI/") || path.Contains("Audio_MusicStems");
            if (expectsMono && clip.channels != 1)
                res.warnings.Add($"3D/Voice audio clip has {clip.channels} channels (spec expects Mono 1 ch).");
            if (expectsStereo && clip.channels != 2)
                res.warnings.Add($"2D Ambience/UI/Music clip has {clip.channels} channels (spec expects Stereo 2 ch).");
        }

        res.passed = res.errors.Count == 0;
        return res;
    }

    private static void ValidateRawHeightmaps(ValidationReport report)
    {
        string contentDir = Path.GetFullPath("Assets/Content");
        if (!Directory.Exists(contentDir)) return;

        string[] rawFiles = Directory.GetFiles(contentDir, "*.raw", SearchOption.AllDirectories);
        Array.Sort(rawFiles, StringComparer.OrdinalIgnoreCase);

        foreach (string fullPath in rawFiles)
        {
            string relPath = ToAssetRelativePath(fullPath);
            var res = new AssetCheckResult { path = relPath, type = "RAW_HEIGHTMAP", passed = true };

            var fi = new FileInfo(fullPath);
            res.byteSize = fi.Length;
            res.width = ExpectedHeightmapDimension;
            res.height = ExpectedHeightmapDimension;

            if (fi.Length != ExpectedHeightmapBytes)
            {
                res.errors.Add(
                    $"Heightmap byte size is {fi.Length} (expected {ExpectedHeightmapBytes} bytes for " +
                    $"{ExpectedHeightmapDimension}x{ExpectedHeightmapDimension} 16-bit uint16)."
                );
            }
            else
            {
                // Verify heightmap contains non-flat 16-bit elevation data.
                byte[] data = File.ReadAllBytes(fullPath);
                ushort minVal = ushort.MaxValue;
                ushort maxVal = ushort.MinValue;
                int strideBytes = 128; // sample every 64th uint16 for fast verification
                for (int i = 0; i + 1 < data.Length; i += strideBytes)
                {
                    ushort v = (ushort)(data[i] | (data[i + 1] << 8));
                    if (v < minVal) minVal = v;
                    if (v > maxVal) maxVal = v;
                }
                if (maxVal == minVal)
                    res.errors.Add($"Heightmap appears completely flat (constant uint16 value {minVal}).");
            }

            res.passed = res.errors.Count == 0;
            report.results.Add(res);
        }
    }

    private static void ValidateUiSvgPresence(ValidationReport report)
    {
        string contentDir = Path.GetFullPath("Assets/Content");
        if (!Directory.Exists(contentDir)) return;

        // Locate any staged UI_* package directory (e.g. Assets/Content/Staged/UI_TacticalSymbology01).
        string[] uiDirs = Directory.GetDirectories(contentDir, "UI_*", SearchOption.AllDirectories);
        Array.Sort(uiDirs, StringComparer.OrdinalIgnoreCase);

        foreach (string uiDir in uiDirs)
        {
            string relDir = ToAssetRelativePath(uiDir);
            var res = new AssetCheckResult { path = relDir, type = "UI_SVG_PACK", passed = true };

            string[] svgFiles = Directory.GetFiles(uiDir, "*.svg", SearchOption.AllDirectories);
            if (svgFiles.Length == 0)
            {
                res.errors.Add($"UI pack '{relDir}' contains 0 .svg master vector files (spec requires .svg sources).");
            }
            else
            {
                int emptyOrInvalid = 0;
                foreach (string svg in svgFiles)
                {
                    var fi = new FileInfo(svg);
                    if (fi.Length == 0)
                    {
                        emptyOrInvalid++;
                        continue;
                    }
                    string head = File.ReadAllText(svg);
                    if (head.IndexOf("<svg", StringComparison.OrdinalIgnoreCase) < 0)
                        emptyOrInvalid++;
                }
                if (emptyOrInvalid > 0)
                    res.errors.Add($"UI pack '{relDir}' has {emptyOrInvalid} empty or malformed .svg file(s).");
            }

            res.passed = res.errors.Count == 0;
            report.results.Add(res);
        }
    }

    private static string ToAssetRelativePath(string fullPath)
    {
        string projectRoot = Directory.GetCurrentDirectory().Replace('\\', '/').TrimEnd('/') + "/";
        string normalized = fullPath.Replace('\\', '/');
        if (normalized.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase))
            return normalized.Substring(projectRoot.Length);
        return normalized;
    }

    private static Bounds Encapsulate(Bounds a, Bounds b)
    {
        a.Encapsulate(b);
        return a;
    }
}
