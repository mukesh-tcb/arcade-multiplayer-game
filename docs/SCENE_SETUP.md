# Scene Setup — Arena (Milestone 1 Offline Prototype)

Follow these steps **in order** in Unity to get a playable match running against AI bots.

> **Assumed:** You've opened this folder in Unity 6 LTS with the **3D (URP)** template.

---

## 1. Create the Arena scene

1. **File → New Scene → Standard (URP)** → Save as `Assets/_Project/Scenes/Arena.unity`
2. In the scene:
   - Delete the default cube/plane (keep Main Camera + Directional Light)
   - **GameObject → 3D Object → Cylinder** → rename **ArenaFloor**
     - Position: `(0, 0, 0)`
     - Scale: `(20, 0.5, 20)` (radius 10, thickness 0.5)
     - Add a nice URP material (any color; later replace with neon shader)
   - **GameObject → Create Empty** → rename **ArenaCenter** at `(0, 0, 0)` (used as spawn reference)

## 2. Set up the camera

- Select **Main Camera**
  - Position: `(0, 18, -12)`
  - Rotation: `(55, 0, 0)` (top-down angled view)
  - Camera → Clear Flags: Solid Color, background dark
- Later: replace with **Cinemachine Virtual Camera** for smooth follow

## 3. Create ScriptableObject assets

In **Project window** → `Assets/_Project/ScriptableObjects/`:

1. **Right-click → Create → Knockdown Arena → Match Config** → name `MatchConfig_Default`
   - Leave defaults (60s match, 15s shrink delay, 30s shrink duration)

2. **Create → Knockdown Arena → Character Data** → name `CharacterData_Default`
   - moveSpeed: 6, dashForce: 25, knockbackForce: 10

3. **Create → Knockdown Arena → Power-Up Data** — create 4 of these:
   - `PowerUp_Heavy` — type=Heavy, pickupColor red, massMultiplier=2, knockbackMultiplier=1.5
   - `PowerUp_Speed` — type=Speed, pickupColor cyan, speedMultiplier=1.5
   - `PowerUp_Shield` — type=Shield, pickupColor green
   - `PowerUp_Shockwave` — type=Shockwave, pickupColor magenta, shockwaveRadius=5

## 4. Create the Player prefab

1. **GameObject → 3D Object → Capsule** → rename **Player**
   - Position: `(0, 1, 0)`
   - Add component: **Rigidbody** (auto-added by PlayerPhysics)
   - Add component: **PlayerPhysics** → assign `CharacterData_Default`
   - Add component: **PlayerHealth** → startingLives = 1
   - Add component: **PlayerRegistrar**
   - Add component: **PlayerInput** (from Unity Input System)
     - Actions: drag in `Assets/_Project/InputActions/PlayerInputActions.inputactions`
     - Default Scheme: Keyboard&Mouse
     - Behavior: Invoke Unity Events
   - Add component: **PlayerInputProvider** → assign the **PlayerInput** component
   - Add component: **PlayerController** → assign `CharacterData_Default` and drag the **PlayerInputProvider** into the `inputProviderBehaviour` slot
   - Set **Tag** to `Player`
2. Drag the GameObject into `Assets/_Project/Prefabs/` to create the **Player** prefab
3. Delete the scene instance (we'll spawn it via MatchManager)

## 5. Create the AI Bot prefab

1. Duplicate the Player prefab → rename **Bot**
2. On the Bot prefab:
   - **Remove** `PlayerInput`, `PlayerInputProvider`
   - **Add** `AIBotController` → drag it into `PlayerController.inputProviderBehaviour`
   - Give it a different material color (e.g., red) to distinguish from the Player
   - Remove the `Player` tag (leave Untagged or add a `Bot` tag)
3. Save as prefab in `Assets/_Project/Prefabs/Bot.prefab`

## 6. Create Power-up pickup prefabs

For each of the 4 power-ups:

1. **GameObject → 3D Object → Sphere** → scale `(0.8, 0.8, 0.8)`
2. Add a trigger Collider (enable **Is Trigger**)
3. Add component: **PowerUpPickup** → assign the matching `PowerUpDataSO`
   - Assign the Mesh Renderer to `visualRenderer` slot
4. Save as prefab: `Assets/_Project/Prefabs/Pickup_Heavy.prefab`, `Pickup_Speed.prefab`, etc.
5. In each `PowerUpDataSO`, assign the matching pickup prefab to the `pickupPrefab` slot

## 7. Create the Power-up Spawner

1. **GameObject → Create Empty** → rename **PowerUpSpawner**
2. Add component: **PowerUpSpawner**
   - Assign `MatchConfig_Default`
   - Assign all 4 `PowerUpDataSO` assets to the `powerUpPool` array
   - Drag **ArenaCenter** into `arenaCenter` slot
   - spawnRadius: 8

## 8. Create the Arena Shrink System

1. **GameObject → Create Empty** → rename **ArenaShrinkSystem**
2. Add component: **ArenaShrinkSystem**
   - Assign `MatchConfig_Default`
   - Drag **ArenaFloor** into `arenaVisual` slot

## 9. Create the Arena Bounds

1. **GameObject → Create Empty** → rename **ArenaBounds**
2. Add component: **ArenaBounds**
   - knockoutYThreshold: -5

## 10. Spawn points

1. Create 8 empty GameObjects around the arena at radius 6:
   - `SpawnPoint_0` at `(6, 1, 0)`, `SpawnPoint_1` at `(4.2, 1, 4.2)`, `SpawnPoint_2` at `(0, 1, 6)`,
     `SpawnPoint_3` at `(-4.2, 1, 4.2)`, `SpawnPoint_4` at `(-6, 1, 0)`,
     `SpawnPoint_5` at `(-4.2, 1, -4.2)`, `SpawnPoint_6` at `(0, 1, -6)`, `SpawnPoint_7` at `(4.2, 1, -4.2)`

## 11. Create the Match Manager

1. **GameObject → Create Empty** → rename **MatchManager**
2. Add component: **MatchManager**
   - Config: `MatchConfig_Default`
   - DefaultCharacter: `CharacterData_Default`
   - ArenaShrink: drag `ArenaShrinkSystem`
   - PowerUpSpawner: drag `PowerUpSpawner`
   - SpawnPoints: drag all 8 spawn point transforms
   - PlayerPrefab: drag `Player.prefab`
   - AiBotPrefab: drag `Bot.prefab`
   - BotCount: 3

## 12. Create the HUD (Canvas)

1. **GameObject → UI → Canvas**
2. Under Canvas, create 3 child panels (empty GameObjects with RectTransform + optional background):
   - **CountdownPanel** — contains a large center TMP text (drag a **TextMeshPro** text, name it `CountdownText`)
   - **HUDPanel** — contains 2 TMP texts: `TimerText` (top center), `AliveCountText` (top right)
   - **EndPanel** — contains `ResultText` (center) and a **Button** named `RestartButton`
3. On the Canvas, add component: **HUDController**
   - Wire all text/panel references
   - Drag **MatchManager** into the matchManager slot

## 13. First playtest

1. **File → Save Scene**
2. **Edit → Project Settings → Player → Other Settings → Active Input Handling** = **Input System Package (New)**
3. Press ▶ Play
4. You should see: countdown → match starts → you can move with WASD and dash with Space → bots chase you → arena shrinks after 15s → power-ups spawn every 10s → match ends when one remains or 60s elapse.

### Expected issues on first run
- If a script says "missing reference" in console → a slot wasn't assigned in the inspector
- If dash doesn't fire → check that `PlayerInput.Actions` is set to `PlayerInputActions.inputactions`
- If bots don't move → verify `AIBotController` is dragged into the bot's `PlayerController.inputProviderBehaviour`
- If players pass through each other → add colliders and disable Is Trigger on the capsule collider

**Tell me any compile errors or missing reference errors and I'll fix them.**

---

## Once Milestone 1 runs

We move to **Milestone 2: multiplayer** — Photon Fusion 2 integration, matchmaking, network sync. That's the next major block of code.
