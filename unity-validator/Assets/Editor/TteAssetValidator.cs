using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class TteAssetValidator
{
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
    }

    [Serializable]
    private class ValidationReport
    {
        public string unityVersion;
        public string timestampUtc;
        public int totalAssets;
        public int passedAssets;
        public int failedAssets;
        public List<AssetCheckResult> results = new List<AssetCheckResult>();
    }

    public static void RunAll()
    {
        var report = new ValidationReport
        {
            unityVersion = Application.unityVersion,
            timestampUtc = DateTime.UtcNow.ToString("o")
        };

        string[] fbxGuids = AssetDatabase.FindAssets("t:Model", new[] { "Assets/Content" });
        foreach (string guid in fbxGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) continue;
            report.results.Add(ValidateModel(path));
        }

        string[] texGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Content" });
        foreach (string guid in texGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
            report.results.Add(ValidateTexture(path));
        }

        report.totalAssets = report.results.Count;
        report.passedAssets = report.results.Count(r => r.passed);
        report.failedAssets = report.results.Count(r => !r.passed);

        string outPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "unity_validation_report.json");
        File.WriteAllText(outPath, JsonUtility.ToJson(report, true));
        Debug.Log($"[TteAssetValidator] Checked {report.totalAssets} assets: {report.passedAssets} passed, {report.failedAssets} failed. Report: {outPath}");

        EditorApplication.Exit(report.failedAssets > 0 ? 1 : 0);
    }

    private static AssetCheckResult ValidateModel(string path)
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
            if (!isAnimClip && !path.Contains("Weapons_") && Mathf.Abs(res.minY) > 0.05f)
                res.warnings.Add($"Ground contact minY={res.minY:F3}m (spec target 0.00m +/- 0.02m).");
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
        if (tex.width == 0 || tex.height == 0)
            res.errors.Add("Invalid texture dimensions.");
        res.passed = res.errors.Count == 0;
        return res;
    }

    private static Bounds Encapsulate(Bounds a, Bounds b)
    {
        a.Encapsulate(b);
        return a;
    }
}
