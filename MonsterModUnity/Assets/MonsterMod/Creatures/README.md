# Creature prefabs

Put one folder per creature here (prefab, model, materials, animator controller, textures).

- Give the creature prefab the AssetBundle label `monsters` (Inspector, bottom right). Its dependencies are pulled in automatically.
- Prefab names must be unique across all mods, so prefix them with `MM_`.
- Use `JVL_Mock` prefixed names to reference vanilla materials, effects and sounds instead of copying them; see the Jotunn asset mocking guide.
- Run **MonsterMod > Validate Creature Prefabs**, then **MonsterMod > Build AssetBundles**.
