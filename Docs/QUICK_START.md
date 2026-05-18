# Quick Start Guide - Chaos Run LAN

## 5-MINUTE SETUP

### Step 1: Open Unity
- Unity 6 (6000.0.x+)
- New 2D (URP) project
- Name it "ChaosRunLAN"

### Step 2: Import Scripts
- Copy everything from `C:\ChaosRunLAN\Assets\Scripts\` to `Assets/Scripts/`
- Copy `Packages/manifest.json` to your project's Packages folder

### Step 3: Create Scenes
Create these scenes in `Assets/Scenes/`:
1. `MainMenu` - Main menu screen
2. `Lobby` - Host/join lobby
3. `Game_Jungle` - First game map
4. `Game_CyberCity` - Second map
5. `Game_LavaWorld` - Third map
6. `Game_IceMap` - Fourth map
7. `Game_SpaceStation` - Fifth map
8. `Game_Factory` - Sixth map
9. `Game_TempleRuins` - Seventh map

### Step 4: Add to Build Settings
File > Build Settings > Add Open Scenes (add all 9 scenes)

### Step 5: Configure Android
Edit > Project Settings > Player:
- Company: ChaosRunStudio
- Product: Chaos Run
- Bundle ID: com.chaosrun.lan
- Scripting Backend: IL2CPP
- Target: ARM64
- Orientation: Landscape Left

### Step 6: Build
File > Build Settings > Android > Build > Save as `ChaosRun.apk`

### Step 7: Test
1. Install APK on 2+ Android devices
2. Device 1: Turn on hotspot, open game, Create Match
3. Device 2: Connect to hotspot, open game, Join Match
4. Play!

---

## SCENE TEMPLATES

### MainMenu Scene
```
Hierarchy:
- Canvas
  - Background (Image)
  - Logo (Image)
  - CreateMatchButton (Button)
  - JoinMatchButton (Button)
  - SettingsButton (Button)
- EventSystem
- GameBootstrap (GameObject with GameBootstrap script)
```

### Lobby Scene
```
Hierarchy:
- Canvas
  - RoomNameText (TMP)
  - PlayerList (Scroll View)
  - ReadyButton (Button)
  - StartButton (Button)
  - LeaveButton (Button)
- EventSystem
- LobbyUI (GameObject with LobbyUI script)
```

### Game Scene (template for all maps)
```
Hierarchy:
- Canvas (HUD)
  - TimerText (TMP)
  - ScoreText (TMP)
  - HealthBar (Slider)
  - AbilityButtons (3 Buttons)
  - JoystickArea (RectTransform)
  - JumpButton (Button)
  - SlideButton (Button)
  - DashButton (Button)
  - PauseButton (Button)
- Main Camera
  - CameraFollow (script)
- World
  - SpawnPoints (5 empty GameObjects)
  - Platforms
  - Hazards
  - Collectibles
- MapManager (GameObject with MapManager script)
- MatchManager (GameObject with MatchManager script)
- HUDController (GameObject with HUDController script)
```

---

## PLAYER PREFAB SETUP

1. Create empty GameObject named "PlayerPrefab"
2. Add components:
   - SpriteRenderer (assign sprite)
   - CapsuleCollider2D (size: 0.5, 1)
   - Rigidbody2D (gravity: 3, fixed angle: true)
   - PlayerController (script)
   - PlayerStats (script)
   - EffectApplier (script)
   - PlayerNetworkSync (script)
   - PlayerAnimationController (script)
   - PlayerNametag (script)
3. Add child "GroundCheck" with small circle collider
4. Save as Prefab: `Assets/Prefabs/Player/PlayerPrefab.prefab`

---

## COMMON ISSUES

| Issue | Solution |
|-------|----------|
| No servers found | Check both devices on same hotspot |
| Can't join | Verify password, check player limit |
| Laggy gameplay | Move devices closer, close background apps |
| APK won't install | Enable "Unknown Sources" in settings |
| Touch not working | Check Input System package installed |
| Black screen | Verify scenes added to Build Settings |
| No sound | Check AudioManager assigned in scene |

---

## NEXT STEPS

1. Add sprites and animations
2. Create map layouts
3. Add particle effects
4. Add sound effects and music
5. Test on multiple devices
6. Optimize for low-end phones
7. Build release APK
8. Share with friends!

---

*For full documentation, see SETUP_GUIDE.md and HOTSPOT_SETUP.md*
