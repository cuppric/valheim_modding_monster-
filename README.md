# Valheim Monster Mod

A creatures mod for Valheim, built with [Jötunn](https://github.com/Valheim-Modding/Jotunn) (JVL) 2.30.3 on BepInEx.
The layout follows Jötunn's official [JotunnModStub](https://github.com/Valheim-Modding/JotunnModStub).

```
MonsterMod.sln
MonsterMod/                  C# plugin (net48, Jotunn via NuGet)
  MonsterMod.cs              BepInEx plugin entry point
  Creatures/                 CreatureRegistry (what to add) + CreatureLoader (how)
  Items/                     ItemRegistry: creature drops and the gear crafted from them
  Animations/                custom player animations for weapons (+ mm_clips console command)
  AssetBundles/              bundles built by Unity, embedded into MonsterMod.dll
  Package/                   Thunderstore manifest + icon, zipped on Release builds
MonsterModUnity/             Unity 6000.0.61f1 project for models, prefabs, animations
  Assets/MonsterMod/Creatures/   creature prefabs go here
  Assets/MonsterMod/Editor/      "MonsterMod" menu: validate prefabs, build bundles
scripts/publish.ps1|sh       post-build: deploy to BepInEx/plugins (Debug) or zip (Release)
```

## One-time setup

1. Install Visual Studio 2022 (".NET desktop development" workload and the .NET Framework 4.8 targeting pack) or Rider.
2. Install [BepInExPack_Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/) and
   [Jotunn](https://thunderstore.io/c/valheim/p/ValheimModding/Jotunn/) into your game.
3. Steam installs of Valheim are found automatically. If yours is elsewhere, or you test through an r2modman profile,
   copy `Environment.props.example` to `Environment.props` and set the paths (it is git-ignored).
4. Open `MonsterMod.sln` and build once. This:
   - publicizes the Valheim assemblies (Jötunn prebuild task, switched on in `DoPrebuild.props`),
   - copies the game, BepInEx, Jötunn and MonsterMod dlls into `MonsterModUnity/Assets/Assemblies`,
   - on Debug, copies `MonsterMod.dll` to `BepInEx/plugins/MonsterMod`.
5. Install Unity **6000.0.61f1** through Unity Hub (the version Valheim uses), then add and open `MonsterModUnity`.
   **Build the C# project before opening Unity the first time**, or Unity drops the script references.

The game dlls in `Assets/Assemblies` are copyrighted and git-ignored; only their `.meta` files are committed,
so script references in prefabs stay stable across machines. Do not import those dlls through Unity.

## Adding a creature

1. **Model it in Unity.** Make a folder under `Assets/MonsterMod/Creatures/<Name>` and build the prefab with the layout
   Jötunn's [creature guide](https://valheim-modding.github.io/Jotunn/tutorials/creatures.html) describes:
   root with `Rigidbody`, `CapsuleCollider`, `ZNetView`, `ZSyncTransform`, `ZSyncAnimation`, `Humanoid` + `MonsterAI`
   (enemies) or `Character` + `AnimalAI` (passive), an `EyePos` child, and a `Visual` child holding the
   `Animator` + `CharacterAnimEvent`. Prefix the prefab name with `MM_` so it can't clash with other mods.
   To reuse vanilla materials, sounds or effects without shipping them, use Jötunn
   [mock references](https://valheim-modding.github.io/Jotunn/tutorials/asset-mocking.html).
   A [ripped Valheim project](https://github.com/Valheim-Modding/Wiki/wiki/Valheim-Unity-Project-Guide) in a second
   Unity window is the easiest way to see how vanilla creatures are set up.
2. **Label it.** Set the prefab's AssetBundle label to `monsters`.
3. **Check and build.** In Unity: `MonsterMod > Validate Creature Prefabs`, then `MonsterMod > Build AssetBundles`.
   Bundles are written straight to `MonsterMod/AssetBundles/`.
4. **Register it.** Add a `CreatureDefinition` to `MonsterMod/Creatures/CreatureRegistry.cs` (there is a commented
   example) with its name token, faction, drops, spawns and translations.
5. **Build the plugin** and launch the game. The BepInEx log shows `Added creature 'MM_...'` for each one;
   `spawn MM_YourCreature` in the dev console (`devcommands`) spawns it.

Commit the built bundles in `MonsterMod/AssetBundles/` so the plugin also builds on machines without Unity.

## Adding a drop or a weapon

1. Add an `ItemDefinition` to `MonsterMod/Items/ItemRegistry.cs` with a name token, recipe and stats.
   Set `PlaceholderClone` to a similar vanilla item so it works in game before its model exists; once a prefab
   with the same name is in the `monsters` bundle, that one is used instead.
2. Add a `DropConfig` for it to the creature in `CreatureRegistry.cs`.
3. For a weapon with its own animations, map vanilla clips to yours in
   `MonsterMod/Animations/WeaponAnimationOverrides.cs` (`mm_clips` in the console lists the vanilla names).

Worked example: [docs/lindworm-gauntlet.md](docs/lindworm-gauntlet.md).

## Releasing

Build in Release. `scripts/publish.ps1` puts `MonsterMod.dll` and the README into `MonsterMod/Package` and zips it
for Thunderstore. Bump the version in `MonsterMod.cs` and `Package/manifest.json` together.
