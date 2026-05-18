# Chaos Run - LAN Multiplayer Mobile Game
## Complete Setup & Build Guide

---

## TABLE OF CONTENTS
1. [Project Overview](#project-overview)
2. [Unity Setup](#unity-setup)
3. [Folder Structure](#folder-structure)
4. [Networking Architecture](#networking-architecture)
5. [Hotspot Multiplayer Setup](#hotspot-multiplayer-setup)
6. [Android Build Configuration](#android-build-configuration)
7. [APK Sharing Guide](#apk-sharing-guide)
8. [Scene Setup](#scene-setup)
9. [Prefab Setup](#prefab-setup)
10. [UI Hierarchy](#ui-hierarchy)
11. [Performance Optimization](#performance-optimization)
12. [Testing Checklist](#testing-checklist)

---

## PROJECT OVERVIEW

**Chaos Run** is a fast-paced multiplayer racing battle game that works FULLY OFFLINE using mobile hotspot or local WiFi. No internet, no servers, no login required.

### Key Features
- 1-5 players on local network
- Host creates hotspot, others connect
- Auto-discovery via UDP broadcast
- 25+ unique abilities/powers
- 7 themed maps with dynamic events
- AI bot support
- Offline save system
- APK shareable via any method

---

## UNITY SETUP

### Required Unity Version
- **Unity 6 (6000.0.x or later)**
- Build Target: Android
- API Level: 29 minimum, 34 recommended

### Required Packages (Package Manager)
1. **Input System** (com.unity.inputsystem)
2. **TextMeshPro** (com.unity.textmeshpro)
3. **2D Sprite** (com.unity.2d.sprite)
4. **2D Tilemap** (com.unity.2d.tilemap)
5. **Addressables** (optional, for asset management)

### Optional Networking Packages
Choose ONE of these (project uses custom LAN system by default):
- **Mirror Networking** (com.unity.multiplayer.mirror)
- **FishNet** (available on GitHub)
- **LiteNetLib** (NuGet package)

---

## FOLDER STRUCTURE

```
ChaosRunLAN/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/
│   │   │   ├── GameBootstrap.cs
│   │   │   ├── GameManager.cs
│   │   │   ├── PlayerStats.cs
│   │   │   ├── EffectApplier.cs
│   │   │   ├── Interfaces.cs
│   │   │   └── SecurityValidator.cs
│   │   ├── Network/
│   │   │   ├── LANServerDiscovery.cs
│   │   │   ├── NetworkManager.cs
│   │   │   └── ServerManager.cs
│   │   ├── Player/
│   │   │   ├── PlayerController.cs
│   │   │   └── MobileInputManager.cs
│   │   ├── Abilities/
│   │   │   ├── AbilityBase.cs
│   │   │   ├── AbilityManager.cs
│   │   │   └── AllAbilities.cs
│   │   ├── UI/
│   │   │   └── UIManager.cs
│   │   ├── Maps/
│   │   │   └── MapManager.cs
│   │   ├── AI/
│   │   │   └── AIBotController.cs
│   │   ├── Audio/
│   │   │   └── AudioManager.cs
│   │   ├── SaveSystem/
│   │   │   └── SaveManager.cs
│   │   └── Utils/
│   ├── Prefabs/
│   │   ├── Player/
│   │   │   ├── PlayerPrefab.prefab
│   │   │   └── BotPrefab.prefab
│   │   ├── Abilities/
│   │   ├── UI/
│   │   └── Maps/
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   ├── Lobby.unity
│   │   ├── Game_Jungle.unity
│   │   ├── Game_CyberCity.unity
│   │   ├── Game_LavaWorld.unity
│   │   ├── Game_IceMap.unity
│   │   ├── Game_SpaceStation.unity
│   │   ├── Game_Factory.unity
│   │   └── Game_TempleRuins.unity
│   ├── Resources/
│   ├── StreamingAssets/
│   └── Plugins/
├── ProjectSettings/
└── Docs/
    └── SETUP_GUIDE.md
```

---

## NETWORKING ARCHITECTURE

### Host-Client Model
```
[HOST DEVICE]
├── Creates local UDP server (port 7777)
├── Broadcasts server info every 1.5s
├── Manages game state
├── Validates all player actions
└── Sends updates to all clients

[CLIENT DEVICES]
├── Scan for UDP broadcasts
├── Connect to discovered host
├── Send input to host
└── Receive state updates
```

### UDP Broadcast Format
```
CHAOSRUN_HOST|version|roomName|players|maxPlayers|hasPassword|hostIP|port
```

### Message Types
| ID | Type | Direction | Description |
|----|------|-----------|-------------|
| 1 | ConnectRequest | Client->Host | Join request |
| 2 | ConnectResponse | Host->Client | Join accepted |
| 3 | Disconnect | Either | Player left |
| 4 | Heartbeat | Both | Keep-alive |
| 10 | PlayerState | Host->Client | Position/state sync |
| 11 | PlayerInput | Client->Host | Movement input |
| 20 | AbilityUsed | Client->Host | Ability activation |
| 21 | AbilityEffect | Host->Client | Ability result |
| 30 | MatchStart | Host->Client | Begin match |
| 31 | MatchEnd | Host->Client | End match |

---

## HOTSPOT MULTIPLAYER SETUP

### Step-by-Step Flow

#### HOST PLAYER:
1. Open Chaos Run
2. Tap "Create Match"
3. Turn ON Mobile Hotspot
   - Settings > Network > Hotspot & Tethering
   - Set hotspot name and password
   - Turn ON
4. Game automatically starts local server
5. Wait for friends to join
6. Tap "Start Match" when ready

#### CLIENT PLAYERS:
1. Connect to host's hotspot
   - Settings > WiFi
   - Select host's hotspot name
   - Enter password
2. Open Chaos Run
3. Game automatically finds host
4. Tap the discovered server
5. Tap "Join"
6. Wait for host to start match

### Network Requirements
- All devices on same subnet (192.168.x.x or 10.x.x.x)
- Host device must have hotspot enabled
- No internet connection needed
- Firewall must allow UDP on port 7777-7779

---

## ANDROID BUILD CONFIGURATION

### Player Settings
```
Edit > Project Settings > Player

Company Name: ChaosRunStudio
Product Name: Chaos Run
Default Namespace: ChaosRun
Version: 1.0.0
Bundle Identifier: com.chaosrun.lan

Other Settings:
- Scripting Backend: IL2CPP
- Target Architectures: ARM64
- API Compatibility Level: .NET Standard 2.1
- Stripping Level: Medium
- Managed Stripping Level: Medium

Resolution and Presentation:
- Default Orientation: Landscape Left
- Render Outside Safe Area: True
- Status Bar Hidden: True

Splash Screen:
- Show Unity Splash: False (if licensed)
- Custom splash image

Icon:
- Override for Android: True
- Adaptive Icon: True
```

### Publishing Settings
```
- Keystore: Create new or use existing
- Key Alias: chaosrun
- Minify: ProGuard (Release)
- Custom Main Manifest: True
```

### Android Manifest (Plugins/Android/AndroidManifest.xml)
```xml
<?xml version="1.0" encoding="utf-8"?>
<manifest xmlns:android="http://schemas.android.com/apk/res/android"
    package="com.chaosrun.lan"
    android:versionCode="1"
    android:versionName="1.0.0">

    <uses-permission android:name="android.permission.INTERNET" />
    <uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
    <uses-permission android:name="android.permission.ACCESS_WIFI_STATE" />
    <uses-permission android:name="android.permission.CHANGE_WIFI_STATE" />
    <uses-permission android:name="android.permission.ACCESS_FINE_LOCATION" />
    <uses-permission android:name="android.permission.ACCESS_COARSE_LOCATION" />
    <uses-permission android:name="android.permission.VIBRATE" />
    <uses-permission android:name="android.permission.WAKE_LOCK" />

    <uses-feature android:name="android.hardware.touchscreen" android:required="true" />
    <uses-feature android:name="android.hardware.wifi" android:required="false" />

    <application
        android:label="Chaos Run"
        android:icon="@mipmap/app_icon"
        android:theme="@style/UnityThemeSelector"
        android:usesCleartextTraffic="true"
        android:networkSecurityConfig="@xml/network_security_config">

        <activity android:name="com.unity3d.player.UnityPlayerActivity"
            android:label="@string/app_name"
            android:screenOrientation="landscape"
            android:launchMode="singleTask"
            android:configChanges="mcc|mnc|locale|touchscreen|keyboard|keyboardHidden|navigation|orientation|screenLayout|uiMode|screenSize|smallestScreenSize|fontScale|layoutDirection|density"
            android:resizeableActivity="false"
            android:hardwareAccelerated="false">
            <intent-filter>
                <action android:name="android.intent.action.MAIN" />
                <category android:name="android.intent.category.LAUNCHER" />
            </intent-filter>
            <meta-data android:name="unityplayer.UnityActivity" android:value="true" />
        </activity>
    </application>
</manifest>
```

### Build Settings
```
File > Build Settings

Platform: Android
Texture Compression: ASTC
Build System: Gradle
Export Project: False (for direct APK)

Scenes in Build:
0. MainMenu
1. Lobby
2. Game_Jungle
3. Game_CyberCity
4. Game_LavaWorld
5. Game_IceMap
6. Game_SpaceStation
7. Game_Factory
8. Game_TempleRuins
```

---

## APK SHARING GUIDE

### Methods to Share APK

#### 1. SHAREit
1. Build APK in Unity
2. Open SHAREit on both devices
3. Sender: Select APK file
4. Receiver: Accept transfer
5. Install APK on receiver device

#### 2. Nearby Share (Android)
1. Enable Nearby Share on both devices
2. Long-press APK file
3. Tap Share > Nearby Share
4. Accept on receiving device
5. Install

#### 3. Bluetooth
1. Pair devices via Bluetooth
2. Send APK via Bluetooth
3. Accept and install

#### 4. Direct File Transfer
1. Copy APK to USB drive / SD card
2. Transfer to target device
3. Enable "Install from Unknown Sources"
4. Install APK

### Important Notes
- NO Play Store dependency
- NO online activation required
- NO forced login
- Works immediately after install
- All data saved locally

---

## SCENE SETUP

### MainMenu Scene
```
Canvas (Screen Space - Overlay)
├── Background (Image)
├── Logo (Image)
├── PlayButton (Button)
├── CreateMatchButton (Button)
├── JoinMatchButton (Button)
├── SettingsButton (Button)
├── ShopButton (Button)
└── CreditsButton (Button)

EventSystem
GameManager (with GameManager script)
AudioManager (with AudioManager script)
```

### Lobby Scene
```
Canvas
├── RoomNameText (TMP)
├── PlayerList (Scroll View)
│   └── PlayerListContent
│       └── PlayerItemPrefab
├── ReadyButton (Button)
├── StartButton (Button - Host only)
├── BackButton (Button)
└── MapSelector (Dropdown)

ServerBrowser (Panel)
├── ServerList (Scroll View)
├── RefreshButton (Button)
└── NoServersText (TMP)
```

### Game Scene Template
```
Canvas (HUD)
├── TimerText (TMP)
├── ScoreText (TMP)
├── HealthBar (Slider)
├── AbilityButtons (Horizontal Layout)
│   ├── Ability1Button
│   ├── Ability2Button
│   └── Ability3Button
├── JoystickArea (RectTransform)
│   └── JoystickHandle
├── JumpButton (Button)
├── SlideButton (Button)
├── DashButton (Button)
├── PauseButton (Button)
└── PositionText (TMP)

World
├── SpawnPoints (empty GameObjects)
├── Platforms
├── Hazards
├── BoostPads
├── Collectibles
├── MovingPlatforms
└── BackgroundLayers

MapManager (with MapManager script)
SecurityValidator (with SecurityValidator script)
```

---

## PREFAB SETUP

### Player Prefab
```
PlayerPrefab
├── SpriteRenderer (character sprite)
├── CapsuleCollider2D
├── Rigidbody2D
│   └── Gravity Scale: 3
│   └── Fixed Angle: true
├── PlayerController (script)
├── PlayerStats (script)
├── EffectApplier (script)
├── Animator
│   └── Animator Controller
└── GroundCheck (empty child)
    └── CircleCollider2D (trigger)
```

### Bot Prefab
```
BotPrefab (same as PlayerPrefab)
└── AIBotController (script)
```

---

## UI HIERARCHY

### Screen Flow
```
Main Menu
├── Create Match → Host Lobby → Character Select → Ability Select → Loading → Game
├── Join Match → Server Browser → Join Lobby → Character Select → Loading → Game
├── Settings
├── Shop
└── Credits

Game
├── HUD (always visible)
├── Pause Menu (on pause button)
│   ├── Resume
│   ├── Settings
│   └── Leave Match
└── Results Screen (on match end)
    ├── Winner Display
    ├── Player Rankings
    ├── Rewards
    └── Back to Lobby
```

---

## PERFORMANCE OPTIMIZATION

### For Low-End Devices (2GB RAM)

#### Graphics
```
Quality Settings:
- Anti Aliasing: Disabled
- Shadow Resolution: No Shadows
- Shadow Distance: 0
- Particle Raycast Budget: 0
- Texture Quality: Full Res
- Anisotropic Textures: Disabled
- Realtime GI: Disabled

Rendering:
- Color Space: Gamma
- Graphics API: OpenGLES3
- Multithreaded Rendering: Enabled
- Static Batching: Enabled
- Dynamic Batching: Enabled
```

#### Code Optimization
```
- Object pooling for particles, projectiles, effects
- Disable unnecessary colliders off-screen
- Use simple 2D sprites instead of 3D models
- Limit active particles to 50 max
- Use sprite atlases
- Preload all assets at startup
- Avoid runtime Instantiate/Destroy (use pooling)
```

#### Network Optimization
```
- Send position updates at 20Hz (not every frame)
- Compress network messages
- Use UDP instead of TCP
- Implement client-side prediction
- Smooth interpolation for remote players
- Dead reckoning for movement
```

#### Memory
```
- Target: < 200MB RAM usage
- Use Addressables for lazy loading
- Unload unused assets
- Limit texture sizes to 512x512 max
- Use compressed audio (Vorbis)
```

---

## TESTING CHECKLIST

### LAN Multiplayer
- [ ] Host creates match successfully
- [ ] Clients discover host automatically
- [ ] Join works with one click
- [ ] All players see each other in lobby
- [ ] Ready system works
- [ ] Match starts for all players
- [ ] Player positions sync correctly
- [ ] Abilities work across network
- [ ] Score syncs correctly
- [ ] Disconnect handling works
- [ ] Reconnect works
- [ ] Host migration works

### Gameplay
- [ ] Movement is smooth and responsive
- [ ] Jump works (including double jump)
- [ ] Wall jump works
- [ ] Slide works
- [ ] Dash works
- [ ] All 25 abilities function correctly
- [ ] Map hazards deal damage
- [ ] Boost pads work
- [ ] Moving platforms work
- [ ] Random events trigger
- [ ] AI bots behave correctly

### UI
- [ ] All screens transition correctly
- [ ] Buttons respond to touch
- [ ] Joystick works smoothly
- [ ] HUD displays correct info
- [ ] Results screen shows rankings
- [ ] Settings save and load

### Performance
- [ ] Stable 60 FPS on test device
- [ ] No memory leaks after 30 min
- [ ] Battery drain acceptable
- [ ] APK size under 100MB
- [ ] Loads within 10 seconds

### Offline
- [ ] Works with airplane mode ON
- [ ] Works with hotspot only
- [ ] No internet required at any point
- [ ] Save/load works offline
- [ ] APK installs without Play Store

---

## QUICK START FOR DEVELOPERS

1. **Open Unity Hub** > New Project > 2D (URP) > Unity 6
2. **Import all scripts** from Assets/Scripts/
3. **Create scenes** as listed in Build Settings
4. **Set up prefabs** following prefab structure
5. **Configure Player Settings** per Android Build Configuration
6. **Build APK** > File > Build Settings > Build
7. **Test on device** > Install APK > Turn on hotspot > Play!

---

## TROUBLESHOOTING

### "No servers found"
- Ensure both devices on same WiFi/hotspot
- Check firewall allows UDP port 7777
- Verify host IP is correct (192.168.x.x)
- Try refreshing server list

### "Connection failed"
- Restart both game instances
- Reconnect to hotspot
- Check if host is still running
- Verify max players not reached

### "Game crashes on low-end device"
- Lower graphics quality in settings
- Reduce particle effects
- Disable shadows
- Close background apps

### "APK won't install"
- Enable "Unknown Sources" in settings
- Check Android version compatibility
- Verify APK not corrupted
- Clear package installer cache

---

## LICENSE

This project is provided as-is for educational and personal use.
All code is original and free to modify.

---

*Built with Unity 6 | C# | LAN Multiplayer | Zero Internet Required*
