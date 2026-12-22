using System;
using Jotunn.Entities;
using Jotunn.Managers;
using MonsterMod.Assets;
using UnityEngine;
using Logger = Jotunn.Logger;

namespace MonsterMod.Items
{
    /// <summary>
    ///     Registers every item in <see cref="ItemRegistry" /> with Jotunn's <see cref="ItemManager" />.
    ///     Creature drops only need the item's prefab name, so creatures can drop these items as soon as they exist.
    /// </summary>
    internal static class ItemLoader
    {
        public static void Init(CustomLocalization localization)
        {
            foreach (var def in ItemRegistry.All)
            {
                foreach (var language in def.Translations)
                {
                    localization.AddTranslation(language.Key, language.Value);
                }
            }

            // Placeholder clones need the vanilla prefabs, which only exist once the game has loaded them.
            PrefabManager.OnVanillaPrefabsAvailable += AddAll;
        }

        private static void AddAll()
        {
            // Jotunn keeps custom items across world loads, so this only has to run once.
            PrefabManager.OnVanillaPrefabsAvailable -= AddAll;

            foreach (var def in ItemRegistry.All)
            {
                try
                {
                    Add(def);
                }
                catch (Exception ex)
                {
                    Logger.LogWarning($"Could not add item '{def.PrefabName}': {ex}");
                }
            }
        }

        private static void Add(ItemDefinition def)
        {
            var config = def.Config?.Invoke() ?? new Jotunn.Configs.ItemConfig();
            CustomItem item;
            string source;

            var prefab = MonsterAssets.TryLoad<GameObject>(def.PrefabName, def.Bundle);
            if (prefab != null)
            {
                item = new CustomItem(prefab, def.FixReferences, config);
                source = $"bundle '{def.Bundle}'";
            }
            else if (!string.IsNullOrEmpty(def.PlaceholderClone))
            {
                item = new CustomItem(def.PrefabName, def.PlaceholderClone, config);
                source = $"placeholder clone of {def.PlaceholderClone}";
            }
            else
            {
                Logger.LogWarning($"Item '{def.PrefabName}' is not in bundle '{def.Bundle}' and has no placeholder");
                return;
            }

            if (item.ItemDrop == null)
            {
                Logger.LogWarning($"Item '{def.PrefabName}' has no ItemDrop component");
                return;
            }

            def.Tweak?.Invoke(item.ItemDrop.m_itemData.m_shared);

            if (!ItemManager.Instance.AddItem(item))
            {
                Logger.LogWarning($"Jotunn rejected item '{def.PrefabName}', check the log above for why");
                return;
            }

            Logger.LogInfo($"Added item '{def.PrefabName}' ({source})");
        }
    }
}
