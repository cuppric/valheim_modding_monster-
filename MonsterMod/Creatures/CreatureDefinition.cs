using System;
using System.Collections.Generic;
using Jotunn.Configs;

namespace MonsterMod.Creatures
{
    /// <summary>
    ///     Everything the loader needs to turn one prefab from an AssetBundle into a creature in the game.
    /// </summary>
    internal class CreatureDefinition
    {
        /// <summary>Name of the AssetBundle the prefab lives in (the bundle label set in Unity).</summary>
        public string Bundle = CreatureLoader.DefaultBundle;

        /// <summary>Name of the prefab inside the bundle. Must be unique across all mods.</summary>
        public string PrefabName;

        /// <summary>
        ///     true when the prefab uses JVL_Mock references to vanilla assets (materials, effects, shaders)
        ///     that Jotunn should swap for the real ones at runtime.
        /// </summary>
        public bool FixReferences = true;

        /// <summary>Builds the Jotunn creature config: name token, faction, drops and spawns.</summary>
        public Func<CreatureConfig> Config;

        /// <summary>Localized strings per language, e.g. { "English", { "creature_x", "X" } }.</summary>
        public Dictionary<string, Dictionary<string, string>> Translations =
            new Dictionary<string, Dictionary<string, string>>();
    }
}
