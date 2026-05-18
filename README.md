# 🎮 Chaos Run - LAN Multiplayer Game

> **Fast-paced multiplayer platform fighter that works 100% OFFLINE via mobile hotspot. No internet. No servers. No login required.**

[![Unity](https://img.shields.io/badge/Unity-6.0+-blue.svg)](https://unity.com/)
[![Platform](https://img.shields.io/badge/Platform-Android-green.svg)](https://www.android.com/)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Players](https://img.shields.io/badge/Players-1--5-orange.svg)](#features)

---

## 📸 Screenshots

*Add screenshots here*

---

## ✨ Features

### 🌐 LAN Multiplayer
- **1-5 players** on local network (hotspot or WiFi)
- **Auto-discovery** via UDP broadcast — no IP entry needed
- **Host-client architecture** — one device creates, others join
- **Zero internet required** — works in airplane mode

### 🎮 Gameplay
- **Smooth movement** with acceleration/deceleration
- **Double jump** with coyote time and jump buffering
- **Wall jump** and wall sliding
- **Slide** (reduced hitbox) and **dash** with cooldown
- **25 unique abilities** — fireballs, teleport, tornado, time slow, and more

### 👥 Characters & Customization
- **10 unique characters** — Dash, Bounce, Tank, Swift, Ghost, Spark, Frost, Blaze, Shadow, Nova
- **12 skins** — Classic, Neon, Dark, Gold, Rainbow, Galaxy
- **Unlock system** — earn coins to unlock new characters and skins

### 🗺️ Maps
- **7 themed maps** — Jungle, Cyber City, Lava World, Ice Map, Space Station, Factory, Temple Ruins
- **Dynamic hazards** — falling platforms, spike traps, conveyors, crushers
- **Boost pads** and collectibles
- **Random events** for variety

### 🤖 AI Bots
- **3 difficulty levels** — Easy, Medium, Hard
- **Smart behavior** — threat avoidance, collectible seeking, player chasing
- **Fill empty slots** when not enough human players

### 🏆 Match Types
- **Free For All** — everyone vs everyone
- **Teams** — cooperative team battles
- **King of the Hill** — control the zone
- **Capture the Flag** — steal the enemy flag
- **Last Man Standing** — elimination mode

### 💾 Offline Save System
- **JSON-based local save** — no cloud, no accounts
- **Progress tracking** — coins, score, wins, kills
- **10 achievements** with progress tracking
- **Settings persistence** — volume, graphics, controls

### 🔒 Anti-Cheat
- **Movement speed validation**
- **Damage validation**
- **Cooldown validation**
- **Teleport detection**
- **Auto-kick** for violators

---

## 🚀 Quick Start

### Prerequisites
- **Unity 6** (6000.0.x or later)
- **Android Build Support** module installed
- **Input System** package (included in manifest)
- **TextMeshPro** package (included in manifest)

### Setup
1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR_USERNAME/ChaosRunLAN.git
   ```

2. **Open in Unity**
   - Open Unity Hub → Add → Select the `ChaosRunLAN` folder
   - Wait for scripts to compile

3. **Auto-create all scenes**
   - In Unity menu: `ChaosRun > Auto Setup All Scenes`
   - Click "Create All Scenes"
   - This creates all 9 scenes with full UI hierarchy

4. **Create player prefabs**
   - In Unity menu: `ChaosRun > Prefab Helper`
   - Set up PlayerPrefab and BotPrefab

5. **Press Play** to test in the editor

### Build APK
1. `File > Build Settings > Android`
2. Add all scenes to build
3. Configure Player Settings (see below)
4. Click **Build**

### Player Settings
```
Company Name: ChaosRunStudio
Product Name: Chaos Run
Bundle ID: com.chaosrun.lan
Scripting Backend: IL2CPP
Target Architecture: ARM64
Orientation: Landscape Left
Min API Level: 29 (Android 10)
```

---

## 📱 How to Play (On Devices)

### Host (Player 1)
1. Turn on **Mobile Hotspot** (Settings > Network > Hotspot)
2. Open Chaos Run → Tap **Create Match**
3. Wait for friends to join
4. Tap **Start Match**

### Clients (Players 2-5)
1. Connect to host's **hotspot** (Settings > WiFi)
2. Open Chaos Run → Tap **Join Match**
3. Game auto-discovers the host
4. Tap **Join** → Wait for host to start

### Troubleshooting
| Issue | Solution |
|-------|----------|
| No servers found | Check all devices on same hotspot |
| Can't join | Verify password, check player limit |
| Laggy gameplay | Move devices closer, close background apps |
| APK won't install | Enable "Unknown Sources" in settings |

---

## 📂 Project Structure

```
ChaosRunLAN/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/           # Game managers, state machine
│   │   ├── Network/        # UDP discovery, host-client sync
│   │   ├── Player/         # Movement, input, network sync
│   │   ├── Abilities/      # 25 ability implementations
│   │   ├── UI/             # Menus, HUD, lobby, results
│   │   ├── Maps/           # Map elements, hazards, events
│   │   ├── AI/             # Bot behavior tree
│   │   ├── Audio/          # Music, SFX, volume control
│   │   ├── SaveSystem/     # JSON save, achievements
│   │   ├── Utils/          # Object pool, camera, particles
│   │   └── Editor/         # Build tools, scene setup
│   ├── Prefabs/            # Player, bot, UI prefabs
│   ├── Scenes/             # 9 game scenes
│   └── Resources/          # Runtime-loaded assets
├── Packages/
│   └── manifest.json       # Unity package dependencies
├── ProjectSettings/        # Unity project settings
└── Docs/                   # Documentation files
```

---

## 📊 Script Count

| Category | Scripts | Lines |
|----------|---------|-------|
| Core | 10 | ~1,800 |
| Network | 5 | ~1,400 |
| Player | 4 | ~900 |
| Abilities | 3 | ~800 |
| UI | 9 | ~2,200 |
| Maps | 2 | ~530 |
| AI | 1 | ~230 |
| Audio | 1 | ~210 |
| SaveSystem | 1 | ~355 |
| Utils | 3 | ~400 |
| Editor | 2 | ~780 |
| **Total** | **43** | **~9,600** |

---

## 🎯 Roadmap

### ✅ Completed
- [x] Core game systems
- [x] LAN networking (UDP broadcast)
- [x] Player controller (move, jump, slide, dash)
- [x] 25 abilities
- [x] 10 characters + 12 skins
- [x] 7 map themes
- [x] AI bots
- [x] Save system + achievements
- [x] Anti-cheat
- [x] All UI screens
- [x] Scene auto-setup tools
- [x] Editor build tools

### 🔄 TODO
- [ ] Add sprites and animations
- [ ] Add music and sound effects
- [ ] Create map layouts
- [ ] Add particle effects
- [ ] Test on multiple Android devices
- [ ] Optimize for low-end phones (2GB RAM)
- [ ] Build release APK

---

## 📄 License

This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.

---

## 🙏 Credits

- **Engine:** Unity 6
- **Language:** C#
- **Networking:** Custom UDP (zero dependencies)
- **Assets:** Placeholder (sprites/audio needed)

---

## 📬 Contact

Found a bug? Have a suggestion? [Open an issue](https://github.com/YOUR_USERNAME/ChaosRunLAN/issues) or submit a [pull request](https://github.com/YOUR_USERNAME/ChaosRunLAN/pulls).

**Built with ❤️ for offline LAN multiplayer fun**
