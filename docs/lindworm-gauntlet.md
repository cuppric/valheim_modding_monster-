# Lindworm drops and the fang gauntlets

First creature drop and drop-crafted weapon. Numbers are first-pass and not playtested.

## Loop

Kill a lindworm (Plains, tar pits) → **Lindworm bone knife** (1–2, more from star variants) + Tar (50%, 2–4)
→ forge **Lindworm fang gauntlets** → fists-skill weapon with its own attack animations.

| | Value |
|---|---|
| Bone knife | `MM_LindwormBoneKnife`, material, weight 1, stack 30, not craftable |
| Gauntlets | `MM_LindwormGauntlet`, two-handed fist weapon (Fists skill) |
| Recipe | Forge lvl 3: 6 bone knife, 10 black metal, 8 linen thread, 2 lox pelt (+3/+5/+4/+1 per upgrade) |
| Damage | Flesh Rippers ×1.2 slash, +20 pierce (+4 per level) |
| Special | Middle mouse (secondary attack), "Wyrm's wake": 360° sweep, 3.2 m, 2.5× damage, 2× stagger, 40 stamina |
| Dash | Block + Ctrl (or block + jump) while equipped, "Coil dash": the dodge, 2× distance, +5 stamina, no crouch |

Code: `MonsterMod/Items/ItemRegistry.cs` (items, recipe, stats), `MonsterMod/Creatures/CreatureRegistry.cs`
(lindworm drop table), `MonsterMod/Animations/WeaponAnimationOverrides.cs` (custom animations).

## Moveset

Interactive preview of the moves, timings and VFX: https://claude.ai/artifact/1uEx1Yj9EJZtVZVZUi77gG
(model v2 and the page's files: project files `lindworm/gauntlet/v2/`).

| Move | Input | Wind-up / active / recovery (frames at 30 fps) | Notes |
|---|---|---|---|
| Fang hook | Left click, hit 1 | 8 / 4 / 12 | right flat hook, edge leading |
| Backhand rend | Left click, hit 2 | 7 / 4 / 14 | left rising backhand, rear blade cuts too |
| Worm's fall | Left click, hit 3 | 15 / 5 / 18 | hop + crossing double rake, ground shockwave |
| Wyrm's wake | Middle mouse | 18 / 21 / 22 | charge, 1.5-turn spinning advance, X-slash crescent wave + ice fangs |
| Coil dash | Ctrl + right mouse | 2 / 8 / 8 | low burst, afterimages, dodge i-frames |

The dash settings (key, distance, extra stamina) are in the BepInEx config, section "Fang gauntlets".
`Animations/GauntletDash.cs` hooks the dodge; the member names it patches (`Player.Dodge`, `Player.UpdateDodge`,
`Character.AddRootMotion`, `m_queuedDodgeTimer`) are from memory of the game code, so the first build confirms them.

## What works before any art exists

Each item has a `PlaceholderClone`: until a prefab with the same name is in the `monsters` bundle, the mod
clones a vanilla item so everything is testable now.

- Bone knife clones `WolfClaw` (Fenris claw), gauntlets clone `FistFenrirClaw` (Flesh Rippers),
  keeping their models, icons and animations, with our names, recipe and stats.
- Test: `devcommands`, then `spawn MM_LindwormBoneKnife 6`, and craft at a level 3 forge, or `spawn MM_LindwormGauntlet`.
- The lindworm drop table is ready; it takes effect once the `MM_Lindworm` prefab is in the bundle.

## Making it real

### 1. Models (Blender)

- **Bone knife** (drop, ~300 tris, 128–256 texture): one curved blade with the knuckle socket it tore from,
  same bone colours as the lindworm's sickles. Drop prefab needs ItemDrop, ZNetView, Rigidbody, collider.
- **Gauntlets** (~1.5k tris for the pair, 256–512 texture): black-metal forearm guards with iron bands and runes,
  three bone knives riveted along the top of each forearm, tips sweeping past the knuckles (echoes the
  lindworm's elbow blades). Optional emissive rune strip on its own material slot.
- Export one FBX per item, 1 unit = 1 m. Name objects `LindwormGauntlet_L/_R`, `LindwormBoneKnife`.

### 2. Item prefabs (Unity)

- Open the Flesh Rippers prefab in a ripped Valheim project and copy its layout (`attach` / `attach_left`
  children for each hand, ItemDrop shared data). Keep `m_attack` / `m_secondaryAttack` animation names as they are:
  the override below changes what those play.
- Name the prefabs exactly `MM_LindwormBoneKnife` and `MM_LindwormGauntlet`, label them `monsters`.
  The loader then uses them instead of the placeholder clones automatically; `Tweak` still applies the stats.
- Icons: render one per item into the prefab's ItemDrop icon slot.

### 3. Animations

Valheim can't add states to the player Animator at runtime, so while the gauntlets are equipped the mod swaps
the player's controller for an override that replaces some vanilla clips with ours (all clients, so other
players see it). Steps:

1. In game, equip Flesh Rippers and run `mm_clips` (add a filter word to narrow it). Note the clips its
   attack combo and secondary play. **These names are not filled in yet**; they go in `Overrides` in
   `WeaponAnimationOverrides.cs`.
2. Animate on the Valheim player skeleton (from the ripped project), Humanoid rig in Unity:
   - `MM_Gauntlet_Attack1`: right forearm slash, knives leading.
   - `MM_Gauntlet_Attack2`: left backhand slash.
   - `MM_Gauntlet_Attack3`: both arms rake down, crossing (combo finisher, bigger telegraph).
   - `MM_Gauntlet_Lunge` (secondary): crouch, then lunge with both blades forward, like the lindworm's strike.
3. Keep each clip close to the length of the vanilla clip it replaces and **copy its animation events**
   (the attack trigger and the chain/combo events) to matching frames. The game times damage and combos
   from those events, not from the clip.
4. Label the clips `monsters`, build bundles, rebuild the plugin. The log shows
   `MM_LindwormGauntlet: overriding N player animation clip(s)`; until then it logs which clips are missing and
   keeps vanilla.

## Pattern for other creatures

One drop per creature that feeds one signature item: add an `ItemDefinition` (with a vanilla placeholder) to
`ItemRegistry`, add a `DropConfig` to the creature in `CreatureRegistry`, and, for weapons that move differently,
an entry in `WeaponAnimationOverrides.Overrides`.
