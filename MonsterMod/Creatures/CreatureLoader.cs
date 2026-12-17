using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Managers;
using Jotunn.Utils;
using UnityEngine;
using Logger = Jotunn.Logger;

namespace MonsterMod.Creatures
{
    /// <summary>
    ///     Loads the AssetBundles embedded in the plugin dll and registers every creature in
    ///     <see cref="CreatureRegistry" /> with Jotunn's <see cref="CreatureManager" />.
    /// </summary>
    internal static class CreatureLoader
    {
        /// <summary>Default bundle name; matches the AssetBundle label used in MonsterModUnity.</summary>
        public const string DefaultBundle = "monsters";

        public static void LoadAll(CustomLocalization localization)
        {
            if (CreatureRegistry.All.Count == 0)
            {
                Logger.LogInfo("No creatures registered yet (see Creatures/CreatureRegistry.cs)");
                return;
            }

            foreach (var group in CreatureRegistry.All.GroupBy(def => def.Bundle))
            {
                LoadBundle(group.Key, group.ToList(), localization);
            }
        }

        private static void LoadBundle(string bundleName, List<CreatureDefinition> definitions, CustomLocalization localization)
        {
            // Pass our own assembly explicitly so Jotunn never guesses the wrong one.
            AssetBundle bundle = AssetUtils.LoadAssetBundleFromResources(bundleName, Assembly.GetExecutingAssembly());
            if (bundle == null)
            {
                Logger.LogWarning($"AssetBundle '{bundleName}' is not embedded. Build it from MonsterModUnity " +
                                  "(MonsterMod > Build AssetBundles) and rebuild the plugin.");
                return;
            }

            try
            {
                foreach (var def in definitions)
                {
                    try
                    {
                        Register(bundle, def, localization);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWarning($"Could not add creature '{def.PrefabName}': {ex}");
                    }
                }
            }
            finally
            {
                // Keep the loaded prefabs, drop the bundle's file data.
                bundle.Unload(false);
            }
        }

        private static void Register(AssetBundle bundle, CreatureDefinition def, CustomLocalization localization)
        {
            var prefab = bundle.LoadAsset<GameObject>(def.PrefabName);
            if (prefab == null)
            {
                Logger.LogWarning($"Prefab '{def.PrefabName}' not found in bundle '{bundle.name}'");
                return;
            }

            var config = def.Config?.Invoke() ?? new CreatureConfig();
            if (!CreatureManager.Instance.AddCreature(new CustomCreature(prefab, def.FixReferences, config)))
            {
                Logger.LogWarning($"Jotunn rejected creature '{def.PrefabName}', check the log above for why");
                return;
            }

            foreach (var language in def.Translations)
            {
                localization.AddTranslation(language.Key, language.Value);
            }

            Logger.LogInfo($"Added creature '{def.PrefabName}'");
        }
    }
}
