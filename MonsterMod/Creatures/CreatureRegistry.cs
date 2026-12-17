using System.Collections.Generic;
using Jotunn.Configs;

namespace MonsterMod.Creatures
{
    /// <summary>
    ///     The list of creatures this mod adds. Add one entry per creature prefab built in MonsterModUnity.
    /// </summary>
    internal static class CreatureRegistry
    {
        public static readonly List<CreatureDefinition> All = new List<CreatureDefinition>
        {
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
