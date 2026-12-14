# METRO PULSE — Product & Online Architecture

## Product pillars
1. Instantly readable three-lane endless running.
2. Original heroes, hoverboards/skateboards, visual effects and sound identity.
3. Distinct worlds with modular procedural segments.
4. Short sessions, missions, unlocks and fair progression.
5. Safe connected features and optional monetization.

## Proposed online architecture (not implemented in this starter)
- Authentication: platform sign-in plus guest account upgrade.
- Backend: account profile, inventory, progression and cloud save.
- Leaderboards: server-submitted run summaries with validation.
- Events: scheduled challenges and rotating world themes.
- Real-time multiplayer: separate authoritative service; clients send inputs, server validates state and results.
- Analytics: consent-aware event measurement and crash reporting.
- Privacy: data minimization, deletion/export process, child-safety and regional compliance.

## Monetization principles
- Rewarded ads must be opt-in and grant a clearly described reward.
- Avoid forced ads that interrupt core play.
- Purchases must be optional, transparent and compliant with platform policies.
- Mobile ad SDK integration is separate from web ad monetization. AdSense is not a drop-in mobile-game SDK.
- Never ask players to click ads or incentivize invalid ad activity.

## Production art target
- Original stylized characters with rigged skeletons and locomotion/jump/slide/board animations.
- Modular city kits: station platforms, rails, signs, tunnels, rooftops, plazas and skyline.
- Materials with controlled palette, baked lighting where appropriate, VFX graph/particles and optimized texture atlases.
- LODs, occlusion culling, pooling, mobile shader variants and frame-time budgets.


## Current code drop status
- Local profile and cosmetics: prototype persistence only (PlayerPrefs).
- Missions: local progress and claim logic; no daily server reset.
- Online: interfaces/contracts only; no live backend, login provider or multiplayer server.
- Monetization: no ad SDK included. Integrate only after consent, age-rating, privacy and platform-policy review.
