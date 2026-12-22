using System.Collections.Generic;
using Jotunn.Configs;

namespace MonsterMod.Items
{
    /// <summary>
    ///     Items the mod adds: creature drops and the gear crafted from them.
    ///     Creatures drop these by prefab name in <see cref="Creatures.CreatureRegistry" />.
    ///     Stats and recipes are first-pass numbers, not playtested yet.
    /// </summary>
    internal static class ItemRegistry
    {
        // Prefab names, shared with CreatureRegistry and the animation overrides so they can't drift apart.
        public const string LindwormBoneKnife = "MM_LindwormBoneKnife";
        public const string LindwormGauntlet = "MM_LindwormGauntlet";

        public static readonly List<ItemDefinition> All = new List<ItemDefinition>
        {
            // ── Lindworm (Plains, tar pits) ──────────────────────────────────────────────────────────

            // Drop: the bone blades that grow from the lindworm's elbows and tail.
            new ItemDefinition
            {
                PrefabName = LindwormBoneKnife,
                PlaceholderClone = "WolfClaw", // claw-shaped material; swapped for the real model once it's in the bundle
                Config = () => new ItemConfig
                {
                    Name = "$item_mm_lindwormboneknife",
                    Description = "$item_mm_lindwormboneknife_desc",
                    Enabled = false, // a drop, not craftable
                    Weight = 1f,
                    StackSize = 30,
                },
                Translations =
                {
                    ["English"] = new Dictionary<string, string>
                    {
                        { "item_mm_lindwormboneknife", "Lindworm bone knife" },
                        { "item_mm_lindwormboneknife_desc", "A curved blade of living bone, torn from a lindworm. Still sharp enough to split a lox hide." },
                    },
                },
            },

            // Weapon: bone knives set into an iron-banded gauntlet. Fists skill, fast slashes with a pierce kick.
            new ItemDefinition
            {
                PrefabName = LindwormGauntlet,
                PlaceholderClone = "FistFenrirClaw", // Flesh Rippers: same fist-weapon setup and vanilla claw animations
                Config = () =>
                {
                    var config = new ItemConfig
                    {
                        Name = "$item_mm_lindwormgauntlet",
                        Description = "$item_mm_lindwormgauntlet_desc",
                        CraftingStation = CraftingStations.Forge,
                        MinStationLevel = 3,
                    };
                    config.AddRequirement(LindwormBoneKnife, 6, 3);
                    config.AddRequirement("BlackMetal", 10, 5);
                    config.AddRequirement("LinenThread", 8, 4);
                    config.AddRequirement("LoxPelt", 2, 1);
                    return config;
                },
                Tweak = shared =>
                {
                    // One tier above Flesh Rippers (Mountains): a bit more slash, plus pierce from the seax points.
                    shared.m_damages.m_slash *= 1.2f;
                    shared.m_damages.m_pierce += 20f;
                    shared.m_damagesPerLevel.m_pierce += 4f;

                    // Special (middle mouse = Valheim's secondary attack): "Wyrm's wake", a spinning 360° sweep.
                    // The crescent wave and ice fangs are VFX/projectile prefabs that come with the bundle.
                    var special = shared.m_secondaryAttack;
                    if (special != null)
                    {
                        special.m_attackType = Attack.AttackType.Horizontal;
                        special.m_attackAngle = 360f;
                        special.m_attackRange = 3.2f;
                        special.m_damageMultiplier = 2.5f;
                        special.m_staggerMultiplier = 2f;
                        special.m_attackStamina = 40f;
                    }
                },
                Translations =
                {
                    ["English"] = new Dictionary<string, string>
                    {
                        { "item_mm_lindwormgauntlet", "Lindworm fang gauntlets" },
                        { "item_mm_lindwormgauntlet_desc", "Seax blades of lindworm bone strapped along the forearms, their edges still burning with the worm's cold light. Block and press Ctrl to dash." },
                    },
                },
            },
        };
    }
}
