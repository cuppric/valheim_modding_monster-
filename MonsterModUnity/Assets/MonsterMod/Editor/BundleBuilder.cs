using System.IO;
using UnityEditor;
using UnityEngine;

namespace MonsterMod.Editor
{
    /// <summary>
    ///     Builds every AssetBundle label in this project straight into the plugin project
    ///     (../MonsterMod/AssetBundles), where MonsterMod.csproj embeds them in the dll.
    /// </summary>
    public static class BundleBuilder
    {
        // Relative to the Unity project's Assets folder.
        private const string OutputRelative = "../../MonsterMod/AssetBundles";

        public static string OutputPath =>
            Path.GetFullPath(Path.Combine(Application.dataPath, OutputRelative));

        [MenuItem("MonsterMod/Build AssetBundles", priority = 1)]
        public static void Build()
        {
            if (!CreatureValidator.ValidateAll(logSuccess: false))
            {
                if (!EditorUtility.DisplayDialog("MonsterMod",
                        "Some creature prefabs failed validation (see Console). Build anyway?",
                        "Build anyway", "Cancel"))
                {
                    return;
                }
            }

            Directory.CreateDirectory(OutputPath);

            // Valheim ships Windows/Linux/macOS desktop builds; StandaloneWindows64 bundles are what
            // the community uses for all of them. ChunkBasedCompression (LZ4) loads fast from memory.
            var manifest = BuildPipeline.BuildAssetBundles(
                OutputPath,
                BuildAssetBundleOptions.ChunkBasedCompression,
                BuildTarget.StandaloneWindows64);

            if (manifest == null)
            {
                Debug.LogError("[MonsterMod] AssetBundle build failed, see the Console for errors.");
                return;
            }

            var bundles = manifest.GetAllAssetBundles();
            Debug.Log($"[MonsterMod] Built {bundles.Length} bundle(s) to {OutputPath}: {string.Join(", ", bundles)}. " +
                      "Rebuild MonsterMod.csproj to embed them.");
        }

        [MenuItem("MonsterMod/Open AssetBundles Folder", priority = 2)]
        public static void OpenOutput()
        {
            Directory.CreateDirectory(OutputPath);
            EditorUtility.RevealInFinder(OutputPath);
        }
    }
}
