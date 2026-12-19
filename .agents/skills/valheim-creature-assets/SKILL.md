---
name: valheim-creature-assets
description: Use when designing, modelling, texturing, animating, or spawning a new Valheim creature or prop for the MonsterMod (Blender to Unity to Jotunn). Not for general C# plugin work unrelated to creature assets.
---

# Making Valheim creature assets

Follow this end to end for every new creature: concept, model, texture, rig, animate, export, Unity prefab, Jotunn registration, spawn design.

## 0. Project facts

- Plugin `MonsterMod` (GUID `com.cuppric.monstermod`), net48, JotunnLib 2.30.3 from NuGet. Creatures are data-driven: `MonsterMod/Creatures/CreatureRegistry.cs` holds a list of `CreatureDefinition`, and `CreatureLoader` registers them through Jotunn's `CreatureManager`.
- Unity project `MonsterModUnity/`, Unity 6000.0.61f1 (Valheim's version). Prefabs go in `Assets/MonsterMod/Creatures`, AssetBundle label `monsters`. Menu **MonsterMod > Validate** and **MonsterMod > Build AssetBundles** write to `MonsterMod/AssetBundles`, which the csproj embeds.
- Models are built in Blender 5.3 (often from a Python build script run headless with `bpy`, then pasted into the live Blender session).
- Model files live outside the repo, in `Documents\ValheimModding\<Creature>` on the owner's PC, in versioned folders (`v2/`, `v3/`...).
- Existing creatures: a lindworm (naga-style upright torso, bone scythes, burrows) and a blue-glow armoured dragon knight.

## 1. Design style (look like it belongs in vanilla)

Valheim's look comes from lighting, fog and silhouette, not detail. Iron Gate's stated priority: composition and lighting over texture quality and poly count.

- **Silhouette first.** The creature must be readable as a black shape at 30 m in fog. Exaggerate one or two features (horns, scythes, hunched back, long neck). Test with a flat-black render.
- **Chunky, faceted forms.** Low-poly with visible planes; avoid smooth subdivided organic surfaces. Hard edges on rock/bone/armour, soft shading only on fur and flesh.
- **Proportions:** slightly oversized heads, hands, claws and weapons; thick limbs. Weight reads through mass, not detail.
- **Eyes:** small, dark or glowing; vanilla creatures have no visible pupils. Emotion comes from posture and motion.
- **Palette per biome** (muted, desaturated; one accent colour, often an emissive):
  - Meadows: warm greens, tans, brown fur.
  - Black Forest: dark greens, grey-blue stone, moss; blue glow for greydwarf/troll magic.
  - Swamp: olive, sickly yellow-green, black ooze, rust.
  - Mountains: white/blue-grey, frost, pale fur, icy cyan glow.
  - Plains: straw yellow, sun-bleached bone, ochre.
  - Mistlands: purple-grey, black chitin, faint violet/teal bioluminescence.
  - Ashlands: charcoal, basalt, ember orange/red emissive, cracked lava veins.
  - Deep North: white, glacial blue, dark iron; pale cold light.
  - Ocean: teal, barnacle grey, deep blue.
- **Norse grounding:** draw from the Eddas and folklore (draugr, lindworms, trolls, vaettir, mara, nokken). Runes, carved bone and iron bands for worked items. No sci-fi shapes.
- **Level variants:** vanilla shows 1/2 stars mostly with scale and effects, so keep one mesh and design for tint/scale variants.

## 2. Poly, texture and "pixel depth" budgets

Valheim renders at native resolution; the retro look comes from low-res textures, simple shading, heavy post-processing (bloom, fog, SSAO, colour grading) and in-game sharpening. Do not add a pixelation shader.

| Asset | Tris (LOD0) | Texture | Texel density |
|---|---|---|---|
| Small critter (neck, boar size) | 800-2k | 256-512 | ~128 px/m |
| Standard enemy (greydwarf, draugr) | 2k-5k | 512-1024 | ~128 px/m |
| Large enemy (troll, lindworm, knight) | 5k-9k | 1024 atlas | 64-128 px/m |
| Boss | 10k-20k | 1024-2048 | 64-128 px/m |
| Prop / drop item | 100-1k | 64-256 | 128-256 px/m |

Project working budget so far: ~8k tris, one 1024 atlas per creature.

- **Hand-painted diffuse** with baked AO and soft directional light baked in; little specular. Keep values in the mid range so fog and bloom do the work.
- **Normal map optional.** Use a low-strength baked one only for big forms; skip for small creatures.
- **Emissive on its own material slot** (glow eyes, runes, embers, lava veins) so code can toggle or animate it (enrage, flame variants).
- **Filtering:** bilinear with mipmaps is the safe default; a few vanilla textures use point filtering for a crunchy look. Don't exceed 2048.
- **8-bit sRGB PNG** for diffuse/emissive; linear for normal maps. No alpha unless needed (fur cards, wings).
- LODs: LOD1 at ~50%, LOD2 at ~25% for large creatures, LODGroup cull at ~2-3% screen size.

## 3. Animation style

Vanilla creature animation is snappy, weighty and telegraphed, closer to Zelda/Dark Souls readability than realism. Players must see attacks coming and learn the rhythm to parry and dodge.

- **Wind-up, strike, recovery.** Anticipation 0.4-1.0 s (longer for bigger/heavier hits), active frames short (2-6 frames at 30 fps), recovery 0.5-1.2 s where the creature is punishable.
- **Exaggerated anticipation:** rear back, raise weapon high, lower head before a charge. Bosses get extra-long, unmistakable telegraphs, often with a sound or glow cue.
- **Weight:** heavy creatures ease into motion and hit with holds/overshoot on impact; small ones are twitchy and fast.
- **Idle with life:** breathing, head looks, occasional fidget. Loops of 2-4 s.
- **Locomotion:** walk and run as loops driven by speed; vanilla blends via `forward_speed` / `sideway_speed` / `turn_speed` animator params. Clips should be in-place (Valheim moves the character in code, not with root motion).
- **Hit/stagger:** short flinch (0.3 s) and a longer stagger (1-2 s) used when the stagger bar breaks.
- **Death:** many vanilla creatures collapse briefly or switch to a ragdoll prefab spawned by death effects. Provide a Death clip anyway; decide per creature whether to ragdoll.
- **Frame rate:** author at 30 fps; Unity resamples.

**Standard clip set** (names used in this project):
`Idle, Walk, Run, Attack_<Name> (one per attack), Hit, Stagger, Death` plus optional `Alert/Taunt, Emerge, Burrow, Enrage, Sleep/Wake, Eat, Swim, Fly_Idle, Fly_Forward, Takeoff, Land`.

**Hooks the game needs:**
- Animation events on attack clips calling `OnAttackTrigger` at the strike frame (CharacterAnimEvent). Footstep events on Walk/Run. Verify exact method names against vanilla prefabs (e.g. Troll, Greydwarf) in assembly_valheim before relying on them.
- Attack clips are triggered by the trigger name set in the attack ItemDrop's `m_attackAnimation`; match animator trigger names exactly.
- Spawn-point bones (empties) for projectiles, breath and AoE origins: name them `SP_<Attack>`.
- Easiest path: clone a vanilla creature of similar shape (Jotunn PrefabManager / mocks) and use an AnimatorOverrideController to swap clips, keeping the vanilla state machine.

## 4. Rig and export (Blender)

- Model faces -Y in Blender; export FBX at 1 unit = 1 m, -Z forward, Y up, apply scale (FBX_SCALE_UNITS), bake animation, one action per clip, no leaf bones.
- Generic rig (not Humanoid) for non-human shapes. Keep bone counts 20-60; root bone at hips/ground.
- One mesh object, one armature, max 4 weights per vertex. Materials: `<Name>_Body`, `<Name>_Emissive` (and extras like `_Tar`).
- Name everything `<Creature>_...`. Save a versioned .blend copy before big changes.
- In a live Blender session, wrap `bpy.ops.object.mode_set` in `context.temp_override(window=..., area=<VIEW_3D>, active_object=...)`.

## 5. Unity prefab checklist

- Root: ZNetView, ZSyncTransform, Rigidbody (frozen rotation), CapsuleCollider, Humanoid or Character, MonsterAI, CharacterDrop, Tameable/Procreation if wanted, LevelEffects for star variants.
- Child `Visual` with Animator + CharacterAnimEvent; extra colliders on body parts if large.
- Use Valheim shaders via Jotunn mock materials (`JVLmock_` naming) so lighting and fog match.
- Attacks as ItemDrop prefabs with damage types, attack range, cooldown and animation trigger.
- Effects (hit, death, alert, footsteps) referencing vanilla sfx/vfx via mocks where possible.
- Run **MonsterMod > Validate**, then **Build AssetBundles**, then add a `CreatureDefinition` to `CreatureRegistry.cs`.

## 6. Stats and balance

- Base HP and damage on the biome tier of comparable vanilla creatures. There is no armor stat: use damage modifiers (Weak 1.5x, Resistant 0.5x, Immune) and stagger values.
- Every creature needs a clear weakness the player can discover (fire, pierce, parry window, light).
- Drops should feed a crafting recipe so the creature has a reason to be hunted.

## 7. Spawning (Jotunn SpawnConfig)

Key levers: `Biome`, `BiomeArea` (edge/median), `SpawnAtDay/Night`, `RequiredEnvironments` (weather), `RequiredGlobalKey` (boss progression, e.g. `defeated_bonemass`), `MinAltitude/MaxAltitude`, `Min/MaxOceanDepth`, `Min/MaxTilt`, `SpawnInForest/OutsideForest`, `MinGroupSize/MaxGroupSize`, `GroupRadius`, `MaxSpawned`, `SpawnChance`, `SpawnInterval`, `SpawnDistance`, `Min/MaxLevel`, `HuntPlayer`. Beyond world spawns, use CreatureSpawner (fixed points), SpawnArea (spawner structures), location prefabs, RandomEvents (raids), and custom MonoBehaviours.

### New spawning mechanics to consider

Pick one signature mechanic per creature; it should teach the player something about the creature.

**Environment and time**
1. **Weather-born:** only during a specific weather (thunderstorm spawns a storm wraith at lightning strike points; blizzard spawns frost lindworms). Uses RequiredEnvironments plus a lightning hook.
2. **Moon/phase cycle:** count in-game days; every 7th night is a "blood moon" with a unique spawn table.
3. **Tide and shore:** spawns only at the waterline during calm seas at dawn; retreats into water when hurt.
4. **Fog walkers:** appear only inside dense fog volumes and dissolve if lured into clear air or torchlight.

**Terrain and world interaction**
5. **Burrow ambush:** dormant underground; erupts (Emerge clip) when a player walks within a radius or mines/digs nearby. Fits the lindworm.
6. **Ore guardians:** mining a deposit (copper, silver, black marble) has a chance to wake a creature bound to it.
7. **Tree spirits:** cutting too many trees in one area within a time window summons a vengeful forest vaettir.
8. **Grave disturbance:** digging near burial mounds or opening crypt chests triggers risers from the ground.
9. **Corpse bloom:** creatures killed and left to rot spawn scavengers or fungal offspring after a delay.

**Player-driven**
10. **Noise/heat attraction:** forges, smelters or fires running a long time attract a creature that hunts heat (fire-eating salamander in Ashlands).
11. **Comfort/fear meter:** low comfort, wet and cold players at night attract mara (nightmare spirits).
12. **Greed curse:** carrying lots of coins or a specific treasure makes a hoard creature track the player across biomes.
13. **Offering altars:** place items on a shrine to summon a repeatable, tiered mini-boss with a guaranteed rare drop.
14. **Hunter's trail:** killing many of one species summons an elite "alpha" of that species that hunts the player.

**Creature-driven ecosystems**
15. **Nests that grow:** a nest spawns hatchlings that grow into adults over time; unchecked nests eventually spawn a queen.
16. **Pack leader:** groups spawn around a leader; killing it makes the pack flee or turn on each other.
17. **Parasite hosts:** some vanilla creatures carry a parasite that bursts out as a new enemy on death.
18. **Migration:** herds or swarms travel across the map at set times; players intercept for loot.
19. **Predator and prey:** spawns only where its prey (deer, boar, lox) is present and hunts them, so players see it fighting wildlife first.

**Progression and escalation**
20. **Escalating raids:** a RandomEvent with waves of increasing level, ending with a named champion.
21. **Rift events:** a temporary crack opens near the base, spawning late-biome creatures until its anchor is destroyed.
22. **Adaptive spawns:** resistances shift toward whatever damage type players have used most against it recently.
23. **Echo of the boss:** after a boss dies, a weaker "echo" sometimes appears in its biome at night, dropping trophy fragments.

For each mechanic chosen, document: trigger, cap (MaxSpawned and cooldown, so it cannot flood multiplayer), telegraph (sound, VFX or animation before it appears), counterplay, and whether it needs only SpawnConfig or custom code.

## 8. Deliverables per creature

Per creature folder (versioned subfolders `v2/`, `v3/`): `.blend`, `.fbx`, diffuse/emissive PNGs, build scripts, preview renders (hero, side, head, each attack, contact sheet), and a short design note with stats, attacks, weakness, drops and spawn mechanic.
