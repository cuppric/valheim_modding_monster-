using System;
using System.Collections.Generic;
using Jotunn.Configs;
using MonsterMod.Assets;

namespace MonsterMod.Items
{
    /// <summary>
    ///     One item the mod adds: a creature drop (material, trophy) or something crafted from drops (weapon, armour).
    /// </summary>
    internal class ItemDefinition
    {
        /// <summary>Prefab name of the item. Must be unique across all mods, so prefix it with MM_.</summary>
        public string PrefabName;

        /// <summary>Bundle that holds the item prefab once its model exists.</summary>
        public string Bundle = MonsterAssets.DefaultBundle;

        /// <summary>
        ///     Vanilla item to clone while the bundle has no prefab named <see cref="PrefabName" /> yet.
        ///     The clone keeps the vanilla model, icon and animations, so the item is usable in game before the art is
        ///     done. As soon as a prefab with the same name is in the bundle, that one is used instead.
        /// </summary>
        public string PlaceholderClone;

        /// <summary>true when the bundle prefab uses JVL_Mock references to vanilla assets.</summary>
        public bool FixReferences = true;

        /// <summary>Name token, description token, recipe (crafting station + requirements), weight, stack size.</summary>
        public Func<ItemConfig> Config;

        /// <summary>
        ///     Optional changes to the item's shared data after it is created (damage, skill, attack animation,
        ///     status effects). Runs for both the bundle prefab and the placeholder clone.
        /// </summary>
        public Action<ItemDrop.ItemData.SharedData> Tweak;

        /// <summary>Localized strings per language, e.g. { "English", { "item_x", "X" } }.</summary>
        public Dictionary<string, Dictionary<string, string>> Translations =
            new Dictionary<string, Dictionary<string, string>>();
    }
}
