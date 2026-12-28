#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace PatangLife.Editor
{
    public static class PatangLifeReadinessValidator
    {
        [MenuItem("PATANG LIFE/Validate 3D Milestone Readiness")]
        public static void Validate()
        {
            var missing = new List<string>();
            int humanoidModels = 0, controllers = 0, clips = 0, meshes = 0;
            int materials = 0, scenes = 0, kites = 0, rooftops = 0;

            foreach (string guid in AssetDatabase.FindAssets(""))
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                Object mainAsset = AssetDatabase.LoadMainAssetAtPath(assetPath);
                Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(assetPath);

                // FBX meshes and animation clips are often sub-assets, not the main asset.
                foreach (Object asset in allAssets)
                {
                    if (asset is AnimationClip) clips++;
                    if (asset is Mesh) meshes++;
                    if (asset is Material) materials++;
                    if (asset is AnimatorController) controllers++;
                    if (asset is SceneAsset) scenes++;
                }

                var importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
                if (importer != null && importer.animationType == ModelImporterAnimationType.Human)
                    humanoidModels++;

                string lower = assetPath.ToLowerInvariant();
                if (mainAsset is GameObject)
                {
                    if (lower.Contains("kite")) kites++;
                    if (lower.Contains("roof") || lower.Contains("rooftop")) rooftops++;
                }
            }

            Check(humanoidModels > 0, "Humanoid FBX/model", missing);
            Check(controllers > 0, "Animator Controller", missing);
            Check(clips > 0, "Animation clips (including FBX sub-assets)", missing);
            Check(meshes > 0, "3D mesh assets (including FBX sub-assets)", missing);
            Check(materials > 0, "Materials", missing);
            Check(scenes > 0, "Unity scene", missing);
            Check(kites > 0, "Kite model/prefab (asset path includes kite)", missing);
            Check(rooftops > 0, "Rooftop model/prefab (asset path includes roof)", missing);

            Debug.Log("PATANG LIFE 3D asset audit: humanoid=" + humanoidModels +
                      ", controllers=" + controllers + ", clips=" + clips +
                      ", meshes=" + meshes + ", materials=" + materials +
                      ", scenes=" + scenes + ", kite assets=" + kites +
                      ", rooftop assets=" + rooftops);

            if (missing.Count == 0)
                Debug.Log("Asset presence checks passed. Scene wiring, visual quality and Android device testing still need verification.");
            else
                Debug.LogWarning("3D milestone is NOT asset-ready. Missing: " + string.Join(", ", missing));
        }

        private static void Check(bool condition, string label, List<string> missing)
        {
            if (!condition) missing.Add(label);
        }
    }
}
#endif
