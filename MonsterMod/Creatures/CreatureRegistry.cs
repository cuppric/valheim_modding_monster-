using System.Collections.Generic;
using Jotunn.Configs;
using MonsterMod.Items;

namespace MonsterMod.Creatures
{
    /// <summary>
    ///     The list of creatures this mod adds. Add one entry per creature prefab built in MonsterModUnity.
    /// </summary>
    internal static class CreatureRegistry
    {
        public static readonly List<CreatureDefinition> All = new List<CreatureDefinition>
        {
            // Lindworm: wingless serpent-dragon of the Plains tar pits. Waits for the MM_Lindworm prefab in the
            // bundle (the loader logs a warning until then); its drops and the gauntlet work already.
            new CreatureDefinition
            {
                PrefabName = "MM_Lindworm",
                Config = () =>
                {
                    var config = new CreatureConfig
                    {
                        Name = "$creature_mm_lindworm",
                        Faction = Character.Faction.PlainsMonsters,
                    };
                    // Signature drop: the bone knives from its elbows and tail, crafted into the fang gauntlets.
                    config.AddDropConfig(new DropConfig
                    {
                        Item = ItemRegistry.LindwormBoneKnife,
                        Chance = 100f,
                        MinAmount = 1,
                        MaxAmount = 2,
                        LevelMultiplier = true, // star variants drop more
                    });
                    config.AddDropConfig(new DropConfig
                    {
                        Item = "Tar",
                        Chance = 50f,
                        MinAmount = 2,
                        MaxAmount = 4,
                    });
                    // Spawns are left out until the burrow/erupt behaviour exists; use "spawn MM_Lindworm" to test.
                    return config;
                },
                Translations =
                {
                    ["English"] = new Dictionary<string, string>
                    {
                        { "creature_mm_lindworm", "Lindworm" },
                    },
                },
            },

            // Example, uncomment once a prefab named "MM_ExampleMonster" is in the "monsters" bundle:
            //
            // new CreatureDefinition
            // {
            //     PrefabName = "MM_ExampleMonster",
            //     Config = () =>
            //     {
            //         var config = new CreatureConfig
            //         {
            //             Name = "$creature_mm_examplemonster",
            //             Faction = Character.Faction.ForestMonsters,
            //         };
            //         config.AddDropConfig(new DropConfig
            //         {
            //             Item = "TrophyGreydwarf",
            //             Chance = 10f,
            //             MinAmount = 1,
            //             MaxAmount = 1,
            //         });
            //         config.AddSpawnConfig(new SpawnConfig
            //         {
            //             Name = "MM_ExampleMonster_BlackForest",
            //             Biome = Heightmap.Biome.BlackForest,
            //             SpawnChance = 30f,
            //             SpawnInterval = 600f,
            //             MaxSpawned = 2,
            //             SpawnAtDay = false,
            //         });
            //         return config;
            //     },
            //     Translations =
            //     {
            //         ["English"] = new Dictionary<string, string>
            //         {
            //             { "creature_mm_examplemonster", "Example Monster" },
            //         },
            //     },
            // },
        };
    }
}
