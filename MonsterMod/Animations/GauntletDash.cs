using BepInEx.Configuration;
using HarmonyLib;
using MonsterMod.Items;
using UnityEngine;

namespace MonsterMod.Animations
{
    /// <summary>
    ///     While the fang gauntlets are equipped the dodge becomes a dash ("Coil dash"): block (right mouse) + Ctrl,
    ///     or the usual block + jump. It is still Valheim's dodge underneath (same invincibility frames, stamina and
    ///     network sync), but its root motion is stretched so it travels further and lower, and Ctrl doesn't crouch.
    /// </summary>
    [HarmonyPatch]
    internal static class GauntletDash
    {
        private static ConfigEntry<KeyCode> _dashKey;
        private static ConfigEntry<float> _distance;
        private static ConfigEntry<float> _extraStamina;
        private static bool _dashing;

        public static void Init(ConfigFile config)
        {
            _dashKey = config.Bind("Fang gauntlets", "Dash key", KeyCode.LeftControl,
                "Pressed while blocking (right mouse) with the fang gauntlets equipped, dashes instead of dodging.");
            _distance = config.Bind("Fang gauntlets", "Dash distance multiplier", 2f,
                new ConfigDescription("How much further than a normal dodge the dash travels.",
                    new AcceptableValueRange<float>(1f, 4f)));
            _extraStamina = config.Bind("Fang gauntlets", "Dash extra stamina", 5f,
                "Stamina used on top of the normal dodge cost.");
        }

        private static bool HasGauntlets(Player player) =>
            player && player.m_visEquipment && player.m_visEquipment.m_rightItem == ItemRegistry.LindwormGauntlet;

        // Block + dash key. Runs after the vanilla input handling for the local player only.
        [HarmonyPatch(typeof(Player), nameof(Player.Update)), HarmonyPostfix]
        private static void AfterUpdate(Player __instance)
        {
            if (__instance != Player.m_localPlayer || _dashKey == null || !HasGauntlets(__instance) || !__instance.TakeInput())
            {
                return;
            }

            if (Input.GetKeyDown(_dashKey.Value) && (ZInput.GetButton("Block") || ZInput.GetButton("JoyBlock")))
            {
                // Ctrl is crouch by default; a dash should never leave the player sneaking.
                __instance.SetCrouch(false);

                var dir = __instance.m_moveDir.sqrMagnitude > 0.01f ? __instance.m_moveDir : __instance.transform.forward;
                __instance.Dodge(dir);
            }
        }

        // Any dodge started with the gauntlets (Ctrl or the vanilla jump input) is a dash.
        [HarmonyPatch(typeof(Player), nameof(Player.Dodge)), HarmonyPostfix]
        private static void AfterDodge(Player __instance)
        {
            if (__instance == Player.m_localPlayer && HasGauntlets(__instance))
            {
                _dashing = true;
            }
        }

        // The dodge moves the player by animation root motion; scale it while dashing.
        [HarmonyPatch(typeof(Character), nameof(Character.AddRootMotion)), HarmonyPrefix]
        private static void ScaleRootMotion(Character __instance, ref Vector3 vel)
        {
            if (!_dashing || __instance != Player.m_localPlayer)
            {
                return;
            }

            var player = (Player)__instance;
            if (!player.InDodge())
            {
                return;
            }

            vel *= _distance.Value;
        }

        // Charge the extra stamina once the dodge actually starts, and end the dash when it does.
        [HarmonyPatch(typeof(Player), "UpdateDodge"), HarmonyPostfix]
        private static void AfterUpdateDodge(Player __instance)
        {
            if (!_dashing || __instance != Player.m_localPlayer)
            {
                return;
            }

            if (__instance.InDodge())
            {
                if (_extraStamina.Value > 0f && __instance.m_queuedDodgeTimer <= 0f && !_charged)
                {
                    __instance.UseStamina(_extraStamina.Value);
                    _charged = true;
                }
            }
            else if (__instance.m_queuedDodgeTimer <= 0f)
            {
                _dashing = false;
                _charged = false;
            }
        }

        private static bool _charged;
    }
}
