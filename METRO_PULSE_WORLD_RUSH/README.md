# METRO PULSE: WORLD RUSH — Unity Starter Project

A starter foundation for an original 3D endless-runner game. This is **source code**, not a compiled Android APK, iOS app, or PC executable.

## Target platforms
- Android
- iOS
- Windows / macOS / Linux PC (depending on installed Unity build modules)

## Engine
Unity 6 (6000.0 LTS recommended), C#.
The starter uses Unity's built-in rendering pipeline so it can open without requiring a URP asset setup. A polished URP art pass is planned.

## Open the project
1. Install Unity Hub and a Unity 6 editor.
2. Add Android Build Support (SDK/NDK + OpenJDK), iOS Build Support (macOS required for final iOS build), and your PC build module.
3. In Unity Hub, choose **Add > Add project from disk** and select this folder.
4. Open the project and wait for import.
5. Open `Assets/MetroPulse/Editor/MetroPulseSceneBuilder.cs`.
6. Use **Tools > Metro Pulse > Create Starter Scene**.
7. Open `Assets/MetroPulse/Scenes/MetroPulse_Prototype.unity` and press Play.

## Prototype controls
- A / D or Left / Right: change lane
- Space / W / Up: jump
- S / Down: slide
- Mobile: swipe left/right/up/down
- Escape: unlock cursor (Editor/PC)

## Included
- Three-lane runner controller
- Jump and slide actions
- Follow camera
- Procedural track segments
- Obstacles and collectible coins
- Score, distance and coin HUD
- Basic original visual theme
- Editor tool to create a playable starter scene

## Important limitations
This package is a **first technical prototype foundation**. It does not yet include final character/board 3D models, production-grade animation, sound, online accounts, matchmaking, cloud saves, anti-cheat, live events, analytics, or ad SDK integration. Those require additional implementation, assets, provider setup, testing, and store compliance review.

The game is inspired by the broad endless-runner genre. It must retain original characters, level art, sounds, branding, UI, and assets; do not copy Subway Surfers' protected content.

## Next milestones
1. Replace primitive prototype geometry with original high-quality 3D models and animations.
2. Add skateboard riding, board abilities, character selection and cosmetics.
3. Build a polished world pipeline (modular city, lighting, VFX, weather, LOD, occlusion).
4. Add backend identity, cloud save, leaderboards and asynchronous challenges.
5. Add real-time multiplayer only after server-authoritative movement and anti-cheat design.
6. Integrate rewarded ads (mobile via an appropriate ad SDK) and a separately compliant web monetization build.
7. Performance, accessibility, privacy, age-rating and store certification passes.


## Additional gameplay systems added in the next code pass
- ScriptableObject definitions for characters and skateboards.
- Local player profile persistence (coins, best distance, equipped cosmetics).
- Cosmetic unlock catalog.
- Mission progression and reward claiming.
- Board prefab attachment point.
- Backend interfaces for guest sign-in, cloud profile, leaderboard and real-time race transport.
- Small world-prop animation helper.

These are code foundations. The backend interfaces need a real service adapter and server deployment before online play works. Local PlayerPrefs data is not secure and must not be trusted for competitive rewards.
