using System.Collections.Generic;
using System.Reflection;
using Jotunn.Utils;
using UnityEngine;
using Logger = Jotunn.Logger;

namespace MonsterMod.Assets
{
    /// <summary>
    ///     Loads the AssetBundles embedded in MonsterMod.dll once and keeps them open, so creatures, items and
    ///     animation clips can all be pulled from them at different points of the game's startup.
    /// </summary>
    internal static class MonsterAssets
    {
        /// <summary>Default bundle name; matches the AssetBundle label used in MonsterModUnity.</summary>
        public const string DefaultBundle = "monsters";

        private static readonly Dictionary<string, AssetBundle> Bundles = new Dictionary<string, AssetBundle>();
        private static readonly HashSet<string> Missing = new HashSet<string>();

        /// <summary>Returns the bundle, or null (with one warning) when it has not been built and embedded yet.</summary>
        public static AssetBundle GetBundle(string bundleName = DefaultBundle)
        {
            if (Bundles.TryGetValue(bundleName, out var bundle))
            {
                return bundle;
            }
            if (Missing.Contains(bundleName))
            {
                return null;
            }

            // Pass our own assembly explicitly so Jotunn never guesses the wrong one.
            bundle = AssetUtils.LoadAssetBundleFromResources(bundleName, Assembly.GetExecutingAssembly());
            if (bundle == null)
            {
                Missing.Add(bundleName);
                Logger.LogWarning($"AssetBundle '{bundleName}' is not embedded. Build it from MonsterModUnity " +
                                  "(MonsterMod > Build AssetBundles) and rebuild the plugin.");
                return null;
            }

            Bundles[bundleName] = bundle;
            return bundle;
        }

        /// <summary>Loads an asset if the bundle and the asset exist, otherwise returns null without logging.</summary>
        public static T TryLoad<T>(string assetName, string bundleName = DefaultBundle) where T : Object
        {
            var bundle = GetBundle(bundleName);
            return bundle != null && !string.IsNullOrEmpty(assetName) && bundle.Contains(assetName)
                ? bundle.LoadAsset<T>(assetName)
                : null;
        }
    }
}
