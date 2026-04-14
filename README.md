# Knockdown Arena

**3D arcade multiplayer brawler — be the last one standing in a shrinking arena.**

---

## Game Concept

Top-down physics brawler. 4–8 players spawn in a circular arena. Dash into opponents to knock them off the edge. Arena shrinks every 15 seconds. Last player alive wins.

| Property | Value |
|---|---|
| **Genre** | Arcade, Multiplayer, Physics Brawler |
| **Players** | 4–8 per match |
| **Match length** | 60–90 seconds |
| **Platforms** | Android, iOS, Web (WebGL) |
| **Perspective** | Top-down / slight isometric |
| **Controls** | Joystick (move) + Dash button (1 tap) |
| **Progression** | Cosmetic skins, emotes, trails |
| **Monetization** | Rewarded ads, interstitials, IAP (future) |

### Power-ups (spawn every 10 seconds)
- **Heavy** — 2× mass for 8s (bigger knockback)
- **Speed** — 1.5× movement for 8s
- **Shield** — absorb 1 hit
- **Shockwave** — AoE blast on next dash

---

## Tech Stack

| Layer | Tech | License |
|---|---|---|
| **Engine** | Unity 6 LTS | Personal (free < $200K rev/yr) |
| **Language** | C# | Free |
| **Multiplayer** | Photon Fusion 2 | Free tier (100 CCU) |
| **Backend** | PlayFab (accounts, leaderboards, cloud saves) | Free tier |
| **Analytics** | Firebase Analytics + GameAnalytics | Free |
| **Crash reporting** | Firebase Crashlytics | Free |
| **Ad mediation** | AppLovin MAX (AdMob + Unity Ads + IronSource + AppLovin + Meta) | Free |
| **Async** | UniTask | MIT |
| **DI** | VContainer | MIT |
| **Animations** | DOTween (free version) | Free |
| **Version control** | Git + Git LFS | Free |
| **CI/CD** | GitHub Actions + game-ci | Free |

### Total cost to ship
- **Google Play Developer**: $25 one-time
- **Apple Developer**: $99/year (iOS only, can skip initially)
- **Everything else**: $0

---

## Project Structure

```
arcade-multiplayer-game/
├── Assets/                       # Unity assets (scripts, scenes, prefabs)
│   ├── _Project/                 # Our game code (prefix _ to sort first)
│   │   ├── Scripts/
│   │   │   ├── Core/             # Game loop, match manager
│   │   │   ├── Player/           # Character controller, dash, input
│   │   │   ├── Arena/            # Arena shrinking, bounds, hazards
│   │   │   ├── PowerUps/         # Power-up spawning, effects
│   │   │   ├── Networking/       # Photon Fusion integration
│   │   │   ├── UI/               # Menus, HUD, leaderboards
│   │   │   ├── Backend/          # PlayFab integration
│   │   │   ├── Ads/              # AppLovin MAX wrapper
│   │   │   └── Analytics/        # Firebase + GameAnalytics
│   │   ├── Scenes/
│   │   │   ├── Boot.unity        # Initial scene, loads settings
│   │   │   ├── MainMenu.unity
│   │   │   └── Arena.unity       # Gameplay scene
│   │   ├── Prefabs/
│   │   ├── Materials/
│   │   └── ScriptableObjects/    # Power-up configs, character stats
│   └── ThirdParty/               # Imported packages (Photon, PlayFab, etc.)
├── Packages/                     # Unity package manifest
├── ProjectSettings/              # Unity project config
└── docs/                         # Design docs, architecture notes
```

---

## Setup Instructions (for developers)

### Prerequisites
1. Install **Unity Hub** — https://unity.com/download
2. Install **Unity 6 LTS** (latest stable) via Unity Hub
3. Install **Git LFS** — https://git-lfs.com/
4. Clone this repo:
   ```bash
   git lfs install
   git clone https://github.com/mukesh-tcb/arcade-multiplayer-game.git
   ```

### First-time setup
1. Open Unity Hub → Add → select the cloned folder
2. When prompted for render pipeline, choose **Universal Render Pipeline (URP)** — best for mobile
3. Install these Unity packages via Package Manager:
   - Input System (new)
   - Cinemachine
   - TextMeshPro
   - UI Toolkit
4. Import third-party assets:
   - **Photon Fusion 2** — [Unity Asset Store](https://assetstore.unity.com/packages/tools/network/photon-fusion-267958)
   - **PlayFab SDK** — https://github.com/PlayFab/UnitySDK
   - **AppLovin MAX** — [Unity Asset Store](https://assetstore.unity.com/packages/tools/integration/applovin-max-unity-plugin-155208)
   - **UniTask** — `https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask`
   - **VContainer** — `https://github.com/hadashiA/VContainer.git?path=VContainer/Assets/VContainer`
   - **DOTween** — Free via Asset Store

### Secrets — never commit these
- Photon App ID → set in Photon settings asset
- PlayFab Title ID → set in PlayFab Editor Extensions
- AppLovin SDK Key → set in AppLovin SDK settings
- Firebase config files → `google-services.json` / `GoogleService-Info.plist` in `Assets/` (gitignored)

---

## Development Roadmap

### Milestone 1 — Offline prototype (Week 1–2)
- [ ] 1 character with movement + dash
- [ ] Circular arena with knock-off detection
- [ ] Local AI bot opponents (3 bots)
- [ ] Match loop: spawn → 60s → winner screen
- [ ] Basic camera + UI (HUD, start/end screens)

### Milestone 2 — Multiplayer (Week 3–4)
- [ ] Photon Fusion integration
- [ ] Matchmaking (quick play, 4 players)
- [ ] Network synchronization (position, dash, knockout)
- [ ] Lobby screen

### Milestone 3 — Polish & progression (Week 5–6)
- [ ] Power-up spawning and effects
- [ ] Arena shrinking mechanic
- [ ] 3–5 unlockable character skins
- [ ] PlayFab player accounts + XP/level
- [ ] Leaderboards

### Milestone 4 — Monetization & analytics (Week 7)
- [ ] AppLovin MAX integration
- [ ] Rewarded ad: "Extra life" on knockout
- [ ] Interstitial ad: between matches (capped at every 3rd match)
- [ ] Firebase Analytics events
- [ ] Firebase Crashlytics

### Milestone 5 — Launch (Week 8)
- [ ] Google Play internal testing
- [ ] iOS TestFlight
- [ ] WebGL build → Netlify/Vercel
- [ ] Store listings (icon, screenshots, trailer)
- [ ] Soft launch (single country)

---

## Repository

- **Main branch**: `main` (protected, deploys)
- **Dev branch**: `dev` (integration)
- **Feature branches**: `feature/<short-name>`
- **Commits**: Conventional commits (`feat:`, `fix:`, `chore:`)

## License

Proprietary — all rights reserved.

---

## Contact

Owner: @mukesh-tcb
