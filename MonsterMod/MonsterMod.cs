using BepInEx;
using HarmonyLib;
using Jotunn.Entities;
using Jotunn.Managers;
using Jotunn.Utils;
using MonsterMod.Animations;
using MonsterMod.Creatures;
using MonsterMod.Items;

namespace MonsterMod
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    // Custom creatures are networked prefabs, so every client and the server need the same mod version.
    [NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Minor)]
    internal class MonsterMod : BaseUnityPlugin
    {
        public const string PluginGUID = "com.cuppric.monstermod";
        public const string PluginName = "MonsterMod";
        public const string PluginVersion = "0.1.0";

        // https://valheim-modding.github.io/Jotunn/tutorials/localization.html
        public static CustomLocalization Localization = LocalizationManager.Instance.GetLocalization();

        private void Awake()
        {
            Jotunn.Logger.LogInfo($"{PluginName} {PluginVersion} loading");

            // Items first: creature drops and recipes refer to them by prefab name.
            ItemLoader.Init(Localization);

            // Creatures can be registered as early as Awake; Jotunn keeps them across world loads.
            CreatureLoader.LoadAll(Localization);

            // Custom player animations for weapons (see Animations/WeaponAnimationOverrides.cs).
            GauntletDash.Init(Config);
            var harmony = new Harmony(PluginGUID);
            foreach (var patches in new[] { typeof(WeaponAnimationOverrides), typeof(GauntletDash) })
            {
                try
                {
                    harmony.PatchAll(patches);
                }
                catch (System.Exception ex)
                {
                    // A game update that renames a patched method should cost one feature, not the whole mod.
                    Jotunn.Logger.LogError($"Could not apply {patches.Name}: {ex.Message}");
                }
            }
            CommandManager.Instance.AddConsoleCommand(new ListClipsCommand());
        }
    }
}
