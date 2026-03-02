# Battle Royale Foundation (Unity 2022 LTS URP)

## Setup
1. Open project in Unity 2022 LTS.
2. Ensure packages from `Packages/manifest.json` are restored.
3. Open `Assets/Scenes/Main.unity`.
4. Assign `Assets/Input/InputBindings.asset` to the `InputReader.actions` field on Player.
5. Assign a weapon asset (`Assets/Weapons/Weapon_AR.asset` etc.) to `WeaponSystem.equippedWeapon`.

## Controls
- Move: WASD
- Sprint: Left Shift
- Jump: Space
- Fire: Left Mouse

## Tuning Variables (exact)
- Walk speed: `5.5`
- Sprint speed: `8.5`
- Acceleration time: `0.25`
- Deceleration time: `0.18`
- Coyote time: `0.12`
- Jump height: `1.6`
- Variable jump hold: `0.18`
- Gravity multiplier: `2.0`
- Step offset: `0.4`
- Slope limit: `45`
- Camera distance: `3.6`
- Camera height offset: `1.6`
- Camera spring stiffness: `140`
- Camera damping: `20`

## Weapon Data
- `Weapon_AR.asset` (Falcon AR)
- `Weapon_SMG.asset` (Tempest SMG)
- `Weapon_Sniper.asset` (Atlas Sniper)

Each weapon contains: name, damage, fireRate, recoilCurve, ammoCapacity, headshotMultiplier.

## Acceptance Test Manual Steps
1. **Sprint speed timing:** hold sprint + forward and verify top speed reached by 0.25s in profiler/runtime debug.
2. **Camera collision:** move backward toward wall; camera should stop before clipping due to sphere cast.
3. **Hitscan damage/headshot:** tag a target head collider as `Head`; shoot body/head and compare damage (headshot multiplier applied).
4. **HUD updates:** connect `HUDController` to health and weapon; applying damage/firing updates texts in real time.

## Automated Tests
- EditMode NUnit tests under `Assets/Tests/EditMode/FoundationTests.cs` validate:
  - movement acceleration blending behavior,
  - jump velocity math,
  - health + shield arithmetic.

Run from Unity Test Runner (EditMode).
