# Nepal Yeti Run (Unity)

Touch-based 3D endless runner (Android, portrait) set across Nepal-themed scenery: Kathmandu, Bhaktapur, hills/villages, Annapurna Base Camp, and Everest region. Solo/offline.

## Core gameplay
- **Controls (swipe):** Up = Jump, Down = Slide, Left/Right = lane change (turn sideways).
- **3 lanes**, auto-run, speed ramps with distance.
- **Obstacles:** jump-over / slide-under / lane blockers (plus river rocks, avalanche debris).
- **Yeti rule (exact):** first obstacle hit while safe => obstacle breaks, Yeti spawns behind and chases. Second obstacle hit while chased => Yeti catches player and game ends. (No recovery.)
- **Sections:** river slide (steer lanes on a board, avoid rocks) and avalanche (speed boost, falling debris) as chunk segments.
- **Characters (3, same stats):** Boy, Girl, Nepali Lakhe (stylized mask-dancer). Selected in menu, saved locally.
- **Mode:** Endless.

## Project layout
- `Assets/Scripts/Core` - game state, run loop, camera, bootstrap
- `Assets/Scripts/Player` - movement/collision/character select
- `Assets/Scripts/Input` - swipe input
- `Assets/Scripts/World` - lanes, chunk spawning, obstacles, river/avalanche sections
- `Assets/Scripts/Enemies` - Yeti chase/catch
- `Assets/Scripts/UI` - menu/HUD/pause/game over
- `Assets/Scripts/Services` - encrypted save, audio
- `Assets/Scripts/Editor` - scene bootstrap utility

## Setup (Unity)
1. Install **Unity 6000.0 LTS** (or 2022.3 LTS) with **Android Build Support** (SDK/NDK/OpenJDK).
2. Open the project folder `nepal-yeti-run` in Unity Hub.
3. In Unity: `NepalYetiRun > Setup > Build Scenes` to generate Boot/MainMenu/Run scenes and build settings.
4. Create 3 player prefabs (capsule placeholders are fine to start):
   - Add `CharacterController` + `PlayerController` + `PlayerCollision` + `SwipeInput` reference.
   - Tag player root as `Player`. Layer as default.
   - Save as `Assets/Prefabs/Player_Boy.prefab`, `Player_Girl.prefab`, `Player_Lakhe.prefab` (Lakhe = stylized mask-dancer look).
5. In `Run` scene, assign `CharacterSelector` prefab slots and `SwipeInput` ref on the player prefabs (or on scene object). Assign `ChunkSpawner.player` to the spawned player at runtime (or set via RunController extension).
6. Create chunk prefabs (length ~24m, lanes at x = -2.2, 0, 2.2):
   - Add `Obstacle` components (JumpOver/SlideUnder/LaneBlocker/RiverRock/AvalancheDebris).
   - Add `CoinPickup` (trigger collider) where desired.
   - For river: a trigger volume with `RiverSlideSection` + rock obstacles.
   - For avalanche: trigger with `AvalancheSection` and debris spawner child objects.
   - Group chunks per biome and assign to `ChunkSpawner.biomes` in order: Kathmandu, Bhaktapur, Hills/Villages, ABC, Everest (set min/max distance ranges).
7. Wire UI buttons (Menu Play/character buttons; GameOver Retry/Menu) to `MenuUI` / `GameOverUI` methods in the Inspector.
8. Add audio clips to `AudioManager` (music/SFX) and `YetiController` growl.

## Android build
- Player Settings: Company/Product name, package id `com.yourname.nepalyetirun`, Minimum API 26, Target latest installed, Scripting Backend **IL2CPP**, ARM64 only.
- Orientation: Portrait, disable auto-rotate to landscape.
- Signing: create a release keystore **outside the repo**; never commit it. Configure in Publishing Settings.
- Build: `File > Build Settings > Android > Build` (AAB for Play).

## Security notes (applied)
- Offline-only, **no unnecessary permissions** (no location/contacts/camera/mic/storage/network required).
- Local save is encrypted (AES-GCM) with device-bound key material and integrity tag; tampered/invalid saves fall back to safe defaults. Values are range-validated.
- No secrets/keys hardcoded; keystore kept out of source control (`.gitignore`).
- No PII collection, no third-party analytics/ads SDKs in this build. See `docs/PRIVACY.md`.
- Release hardening: IL2CPP, ARM64, strip symbols, no dev cheats in release. Pin dependencies via `Packages/manifest.json`.
- Limitation: on a rooted device local tamper cannot be fully prevented; this is casual-tamper resistance appropriate for an offline game.

## Tuning (Inspector)
- `PlayerController`: laneOffset, jumpHeight, gravity, slideDuration, coyote/buffer times.
- `GameManager`: base/max speed, ramp.
- `YetiController`: chaseOffset/catchDistance.
- `ChunkSpawner`: chunkLength, visibleChunks, biome distance ranges.

## Next polish ideas
- Add animator controllers (Jump/Slide/TurnLeft/TurnRight/Catch) and real low-poly models.
- Add particle FX (snow, dust, water splash), screen shake, and Nepali-inspired music per biome.
- Add missions/daily challenges and cosmetic unlocks (still offline).
- Add Play Integrity / server-side validation only if you later add leaderboards or IAP.
