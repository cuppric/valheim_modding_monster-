using System.Collections.Generic;
using HarmonyLib;
using MonsterMod.Assets;
using MonsterMod.Items;
using UnityEngine;
using Logger = Jotunn.Logger;

namespace MonsterMod.Animations
{
    /// <summary>
    ///     Gives a weapon its own player animations. Valheim's player Animator can't take new states at runtime, so
    ///     while the weapon is equipped the player's controller is swapped for an AnimatorOverrideController that
    ///     replaces some of the vanilla clips with ours, and swapped back when it is unequipped.
    ///     This runs on every client for every player (VisEquipment is synced), so others see the animation too.
    ///     Technique: https://github.com/Valheim-Modding/Wiki/wiki/Replacing-Valheim-Animations
    /// </summary>
    [HarmonyPatch]
    internal static class WeaponAnimationOverrides
    {
        /// <summary>
        ///     Equipped item prefab name -> (vanilla clip name -> our clip name in the bundle).
        ///     Find the vanilla clip names in game with the console command <c>mm_clips claw</c> while holding
        ///     the weapon, then set the right ones here. Missing clips are skipped, so the weapon keeps the
        ///     vanilla animation until ours are in the bundle.
        /// </summary>
        public static readonly Dictionary<string, Dictionary<string, string>> Overrides =
            new Dictionary<string, Dictionary<string, string>>
            {
                [ItemRegistry.LindwormGauntlet] = new Dictionary<string, string>
                {
                    // Placeholder vanilla names: confirm with mm_clips and fix before the clips go in the bundle.
                    // { "<vanilla claw attack 1>", "MM_Gauntlet_Attack1" },   // left-right forearm slash
                    // { "<vanilla claw attack 2>", "MM_Gauntlet_Attack2" },   // backhand slash
                    // { "<vanilla claw attack 3>", "MM_Gauntlet_Attack3" },   // double downward rake
                    // { "<vanilla claw secondary>", "MM_Gauntlet_Lunge" },    // lunge, both blades forward (secondary)
                },
            };

        private class State
        {
            public Animator Animator;
            public RuntimeAnimatorController Original;
            public string Active; // item whose override is applied, or null
        }

        private static readonly Dictionary<VisEquipment, State> States = new Dictionary<VisEquipment, State>();
        private static readonly Dictionary<string, AnimatorOverrideController> Built =
            new Dictionary<string, AnimatorOverrideController>();

        // UpdateEquipmentVisuals runs every frame on every character with equipment; keep this cheap.
        [HarmonyPatch(typeof(VisEquipment), nameof(VisEquipment.UpdateEquipmentVisuals)), HarmonyPostfix]
        private static void AfterUpdateEquipmentVisuals(VisEquipment __instance)
        {
            if (!__instance.m_isPlayer)
            {
                return;
            }

            string wanted = null;
            if (__instance.m_rightItem != null && Overrides.ContainsKey(__instance.m_rightItem))
            {
                wanted = __instance.m_rightItem;
            }
            else if (__instance.m_leftItem != null && Overrides.ContainsKey(__instance.m_leftItem))
            {
                wanted = __instance.m_leftItem;
            }

            States.TryGetValue(__instance, out var state);
            if (wanted == (state?.Active))
            {
                return;
            }

            if (state == null)
            {
                var animator = __instance.GetComponentInChildren<Animator>();
                if (animator == null)
                {
                    return;
                }
                state = new State { Animator = animator, Original = animator.runtimeAnimatorController };
                PruneDestroyed();
                States[__instance] = state;
            }

            if (wanted == null)
            {
                state.Animator.runtimeAnimatorController = state.Original;
                state.Active = null;
                return;
            }

            var aoc = GetOrBuild(wanted, state.Original);
            state.Animator.runtimeAnimatorController = aoc != null ? (RuntimeAnimatorController)aoc : state.Original;
            state.Active = wanted;
        }

        // Players that left or died leave destroyed VisEquipment keys behind; drop them when a new player shows up.
        private static void PruneDestroyed()
        {
            var dead = new List<VisEquipment>();
            foreach (var key in States.Keys)
            {
                if (!key)
                {
                    dead.Add(key);
                }
            }
            foreach (var key in dead)
            {
                States.Remove(key);
            }
        }

        private static AnimatorOverrideController GetOrBuild(string item, RuntimeAnimatorController original)
        {
            if (Built.TryGetValue(item, out var cached))
            {
                return cached;
            }

            AnimatorOverrideController aoc = null;
            var pairs = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            foreach (var entry in Overrides[item])
            {
                var clip = MonsterAssets.TryLoad<AnimationClip>(entry.Value);
                if (clip == null)
                {
                    Logger.LogInfo($"{item}: clip '{entry.Value}' not in the bundle yet, keeping vanilla '{entry.Key}'");
                    continue;
                }
                var vanilla = FindClip(original, entry.Key);
                if (vanilla == null)
                {
                    Logger.LogWarning($"{item}: no vanilla clip named '{entry.Key}' (list them with mm_clips)");
                    continue;
                }
                pairs.Add(new KeyValuePair<AnimationClip, AnimationClip>(vanilla, clip));
            }

            if (pairs.Count > 0)
            {
                aoc = new AnimatorOverrideController(original) { name = $"{original.name}_{item}" };
                aoc.ApplyOverrides(pairs);
                Logger.LogInfo($"{item}: overriding {pairs.Count} player animation clip(s)");
            }

            // Cache misses too, so a weapon without clips doesn't retry every frame.
            Built[item] = aoc;
            return aoc;
        }

        private static AnimationClip FindClip(RuntimeAnimatorController controller, string name)
        {
            foreach (var clip in controller.animationClips)
            {
                if (clip != null && clip.name == name)
                {
                    return clip;
                }
            }
            return null;
        }
    }
}
