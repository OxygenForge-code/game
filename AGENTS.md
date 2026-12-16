# AGENTS.md

Repository memory for future sessions.

## What this project is

`Verdant Hollow` — an original first-person survival game built entirely from code for Unity
2022.3 LTS. There is **no imported art, audio or scene content**; everything is generated at
runtime. Read `README.md` (Turkish) for the player-facing description and `Docs/TASARIM.md`
for design numbers.

## Hard rules when editing

- No binary assets. No prefabs. No authored scenes. If something is needed, generate it in
  `Assets/Scripts/Core` (`ProcMesh`, `ProcTexture`, `Mats`).
- All custom shaders must stay in `Assets/Resources/Shaders/` so `Shader.Find` works in builds.
- All custom shaders use `Cull Off`, so triangle winding does not matter. Do not "fix" winding.
- Normals are supplied explicitly per vertex; do not call `RecalculateNormals` on combined meshes
  (it would smooth across separate shapes).
- Terrain, prop placement and the player all use `HeightField.SampleHeight`. Never use
  `Physics.Raycast` to find ground height.
- UI is IMGUI in `Assets/Scripts/UI/Hud.cs`. Do not add uGUI/Canvas; the project has no fonts or
  sprites.
- Keep C# at 7.3-compatible syntax (no switch expressions, no target-typed `new`) so the offline
  type-check keeps working.

## Build / run

1. Unity Hub → add this folder → open with 2022.3 LTS (Unity 6 also works).
2. Press Play. `GameBootstrap` builds the valley in ~5–10 s on first play.
3. Optional authored scene: menu `Verdant Hollow → Create Playable Scene`.

## How this repo was verified (no Unity available in the dev container)

There is no Unity Editor here, so verification is done with a stub-based compile plus a numeric
simulation:

```bash
# type check (runtime + editor scripts) against hand-written UnityEngine/UnityEditor stubs
DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 /workspace/.tools/dotnet/dotnet build /workspace/.tools/check

# headless gameplay simulation (boots the game, drives Update by reflection)
DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 /workspace/.tools/dotnet/dotnet run --project /workspace/.tools/sim
```

Both live in `/workspace/.tools` (outside the repo, survives `/tmp` wipes; reinstall the SDK
with `dotnet-install.sh` if it is missing). `Stubs.cs` implements real maths and a real
component graph, and `Time.deltaTime` is a settable field, so `Update` loops can be driven
frame by frame. Use it to check physiology numbers (kcal/h, litres/h, core temperature),
spoilage timing, torch life, animal detection radii, and world generation.

If you change world generation, re-run that simulation and check:

- camp slope ≈ 0, spawn ground == camp height
- river depth 1.0–1.5 m (must stay wadeable)
- objective sites 100–250 m from camp, slope < 0.26
- tree vertex budget stays under ~1 M

## Known gaps

- Never actually run inside Unity: first Play may need light/fog/grass density tuning.
- Save/load restores state and site visuals, but forage regrowth timers reset.
