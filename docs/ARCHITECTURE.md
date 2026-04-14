# Architecture — Knockdown Arena

## Design Principles

1. **Deterministic gameplay where possible** — physics runs on all clients with server authority for critical state (knockouts, match end).
2. **Client-predicted, server-reconciled movement** — Photon Fusion handles this natively.
3. **Modular systems** — each system (Combat, Power-ups, Arena) is independently testable.
4. **ScriptableObject-first data** — all balance numbers (dash force, power-up duration, shrink timings) live in SOs so designers can tweak without code changes.
5. **Dependency Injection via VContainer** — no singletons, no static globals (except engine bootstrap).

---

## System Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                         Application Layer                        │
├─────────────────────────────────────────────────────────────────┤
│  Boot Scene                                                      │
│    ├─ Initialize services (Firebase, PlayFab, AppLovin, Photon)  │
│    ├─ Load player settings / cloud save                          │
│    └─ Transition → MainMenu                                      │
│                                                                  │
│  MainMenu Scene                                                  │
│    ├─ Play button → matchmaking → Arena scene                    │
│    ├─ Shop (skins)                                               │
│    ├─ Leaderboard                                                │
│    └─ Settings                                                   │
│                                                                  │
│  Arena Scene                                                     │
│    ├─ MatchManager (network-synced)                              │
│    ├─ PlayerController (per player, prediction + reconciliation) │
│    ├─ ArenaShrinkSystem (network-synced)                         │
│    ├─ PowerUpSpawner (network-synced)                            │
│    ├─ HUDController (local UI)                                   │
│    └─ Camera (local, follows player)                             │
└─────────────────────────────────────────────────────────────────┘
```

---

## Scripts layout (C# namespaces)

```
KnockdownArena
├── Core
│   ├── GameBootstrapper       — Unity lifecycle hook, VContainer scope
│   ├── MatchManager            — Match phases (Lobby, Playing, Ending)
│   ├── MatchState              — NetworkBehaviour, syncs match phase
│   └── ServiceLocator          — VContainer root
├── Player
│   ├── PlayerController        — NetworkBehaviour, movement input
│   ├── PlayerPhysics           — Rigidbody-based dash, knockback
│   ├── PlayerHealth            — Lives, respawn logic
│   └── PlayerInputProvider     — Wraps new Input System (joystick, dash)
├── Arena
│   ├── ArenaBounds             — Detects knock-offs (OnTriggerExit)
│   ├── ArenaShrinkSystem       — Shrinks arena over time
│   └── ArenaHazardSpawner      — (future) moving hazards
├── PowerUps
│   ├── PowerUpSpawner          — NetworkBehaviour, spawns per config
│   ├── PowerUp (abstract)
│   ├── HeavyPowerUp
│   ├── SpeedPowerUp
│   ├── ShieldPowerUp
│   └── ShockwavePowerUp
├── Networking
│   ├── FusionBootstrap         — Photon Fusion connection
│   ├── Matchmaker              — Quick play, ranked (future)
│   └── SessionManager          — Handles disconnects/reconnects
├── UI
│   ├── HUDController
│   ├── MenuController
│   ├── LeaderboardView
│   └── ShopView
├── Backend
│   ├── PlayFabClient           — Auth, cloud saves, leaderboards
│   └── PlayerProfile           — Local profile cache
├── Ads
│   ├── AdService (interface)
│   ├── AppLovinAdService       — Implementation
│   └── AdPlacements            — Enum: InterstitialPostMatch, RewardedContinue
├── Analytics
│   ├── AnalyticsService (interface)
│   └── FirebaseAnalyticsService
└── Data
    ├── CharacterDataSO         — ScriptableObject: name, model prefab, stats
    ├── PowerUpDataSO           — ScriptableObject: type, duration, effect
    └── MatchConfigSO           — ScriptableObject: match length, shrink timings
```

---

## Networking Model (Photon Fusion 2)

- **Host Migration mode** — one player hosts each match, fallback to another on disconnect
- **State Authority** — host is authoritative for: match state, knockouts, power-up pickups, win condition
- **Input Authority** — each player is authoritative for their own input
- **Lag compensation** — Fusion handles this via tick-based simulation + client prediction

### Network sync priorities
| State | Sync rate | Authority |
|---|---|---|
| Player position/velocity | 30 Hz (interpolated) | Host reconciles |
| Dash events | On-event | Host validates |
| Knockout events | On-event | Host authoritative |
| Power-up spawn/pickup | On-event | Host authoritative |
| Match phase | On-change | Host authoritative |
| Arena shrink progress | On-change | Host authoritative |

---

## Security Considerations

- **Photon App ID** — public key, safe to ship in build (Photon enforces limits server-side)
- **PlayFab Title ID** — public
- **PlayFab SDK Secret Key** — NEVER ship in client; only used server-side (Azure Functions / CloudScript)
- **AppLovin SDK Key** — public, goes in build
- **Anti-cheat** — host-authoritative model. Future: PlayFab CloudScript validation for leaderboard submissions.
- **IAP receipt validation** — server-side via PlayFab (when IAP is added)

---

## Performance Targets

- **Mobile (mid-range)**: 60 FPS, < 250 MB RAM, < 100 MB install size
- **Web (WebGL)**: 30+ FPS on desktop Chrome, < 20 MB initial download
- **Network**: < 30 KB/s per player, < 150ms end-to-end latency target

---

## Build Matrix

| Platform | Build target | CI pipeline |
|---|---|---|
| Android | AAB via Gradle | GitHub Actions (game-ci) |
| iOS | Xcode project → IPA | GitHub Actions (macOS runner) |
| WebGL | Unity WebGL → Netlify/Vercel | GitHub Actions |

---

## Testing Strategy

- **Unit tests**: `Assets/_Project/Tests/` (Unity Test Framework)
  - Combat damage calculations
  - Power-up stacking rules
  - Match state transitions
- **Integration tests**: Multi-client simulation via Fusion's test mode
- **Device testing**: Firebase Test Lab (Android), BrowserStack (iOS)
- **Playtests**: Closed beta via Google Play internal testing + TestFlight

---

## Future Features (post-launch)

- Team mode (2v2v2v2)
- Daily challenges
- Battle pass / season rewards
- Clan system with clan wars
- Tournaments with entry fee → prize pool
- Replay system (save + share)
- Custom arenas (community-made)
