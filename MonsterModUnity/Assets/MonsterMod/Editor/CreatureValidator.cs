using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MonsterMod.Editor
{
    /// <summary>
    ///     Checks creature prefabs against the layout Valheim and Jotunn require
    ///     (https://valheim-modding.github.io/Jotunn/tutorials/creatures.html).
    ///     Components are looked up by type name so this compiles even before the
    ///     Valheim assemblies have been copied into Assets/Assemblies.
    /// </summary>
    public static class CreatureValidator
    {
        // Prefabs under this folder are treated as creatures.
        public const string CreatureFolder = "Assets/MonsterMod/Creatures";

        [MenuItem("MonsterMod/Validate Creature Prefabs", priority = 20)]
        public static void ValidateMenu() => ValidateAll(logSuccess: true);

        public static bool ValidateAll(bool logSuccess)
        {
            var guids = AssetDatabase.FindAssets("t:Prefab", new[] { CreatureFolder });
            var ok = true;
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (!IsCreatureRoot(prefab))
                {
                    continue; // parts, attacks, ragdolls etc. live next to creatures too
                }

                var problems = Validate(prefab, path);
                if (problems.Count > 0)
                {
                    ok = false;
                    Debug.LogError($"[MonsterMod] {path}:\n - " + string.Join("\n - ", problems), prefab);
                }
                else if (logSuccess)
                {
                    Debug.Log($"[MonsterMod] {path}: OK", prefab);
                }
            }

            if (logSuccess && guids.Length == 0)
            {
                Debug.Log($"[MonsterMod] No prefabs in {CreatureFolder} yet.");
            }

            return ok;
        }

        private static bool IsCreatureRoot(GameObject go) =>
            go != null && (go.GetComponent("Character") != null || go.GetComponent("Humanoid") != null);

        public static List<string> Validate(GameObject prefab, string path)
        {
            var problems = new List<string>();

            void Require(string component)
            {
                if (prefab.GetComponent(component) == null)
                {
                    problems.Add($"root is missing {component}");
                }
            }

            Require("ZNetView");
            Require("ZSyncTransform");
            Require("ZSyncAnimation");
            Require("Rigidbody");
            Require("CapsuleCollider");

            var hasAnimalAI = prefab.GetComponent("AnimalAI") != null;
            var hasMonsterAI = prefab.GetComponent("MonsterAI") != null;
            if (!hasAnimalAI && !hasMonsterAI)
            {
                problems.Add("root needs AnimalAI (with Character) or MonsterAI (with Humanoid)");
            }
            if (hasMonsterAI && prefab.GetComponent("Humanoid") == null)
            {
                problems.Add("MonsterAI creatures should use Humanoid, not plain Character");
            }

            var children = prefab.GetComponentsInChildren<Transform>(true);
            if (!children.Any(t => t.name == "EyePos"))
            {
                problems.Add("no child named EyePos (assign it as Character.m_eye)");
            }
            if (!children.Any(t => t.GetComponent("Animator") != null))
            {
                problems.Add("no Animator anywhere in the hierarchy");
            }
            if (!children.Any(t => t.GetComponent("CharacterAnimEvent") != null))
            {
                problems.Add("no CharacterAnimEvent next to the Animator");
            }

            if (string.IsNullOrEmpty(AssetImporter.GetAtPath(path)?.assetBundleName))
            {
                problems.Add("prefab has no AssetBundle label, so it will not be built (use 'monsters')");
            }

            return problems;
        }
    }
}
