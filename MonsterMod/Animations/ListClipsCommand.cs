using System.Linq;
using Jotunn.Entities;
using UnityEngine;

namespace MonsterMod.Animations
{
    /// <summary>
    ///     <c>mm_clips [filter]</c>: prints the local player's animation clip names (and how long each is), to find the
    ///     vanilla clips a custom weapon animation should replace. Equip the vanilla weapon you are copying first.
    /// </summary>
    internal class ListClipsCommand : ConsoleCommand
    {
        public override string Name => "mm_clips";

        public override string Help => "List player animation clips, optionally filtered, e.g. mm_clips claw";

        public override void Run(string[] args)
        {
            var player = Player.m_localPlayer;
            var animator = player ? player.GetComponentInChildren<Animator>() : null;
            if (animator == null || animator.runtimeAnimatorController == null)
            {
                Console.instance.Print("No local player animator yet; load into a world first.");
                return;
            }

            var filter = args.Length > 0 ? string.Join(" ", args).ToLowerInvariant() : null;
            var clips = animator.runtimeAnimatorController.animationClips
                .Where(c => c != null && (filter == null || c.name.ToLowerInvariant().Contains(filter)))
                .GroupBy(c => c.name)
                .Select(g => g.First())
                .OrderBy(c => c.name)
                .ToList();

            foreach (var clip in clips)
            {
                Console.instance.Print($"{clip.name}  ({clip.length:0.00}s)");
            }
            Console.instance.Print($"{clips.Count} clip(s) in {animator.runtimeAnimatorController.name}");
        }
    }
}
