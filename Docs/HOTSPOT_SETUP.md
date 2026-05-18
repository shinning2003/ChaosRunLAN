# Hotspot Multiplayer Setup Guide

## HOW IT WORKS

```
┌─────────────────────────────────────────────────┐
│                 HOST PHONE                       │
│                                                  │
│  1. Opens Chaos Run                              │
│  2. Taps "Create Match"                          │
│  3. Turns ON Mobile Hotspot                      │
│     - Settings > Network > Hotspot               │
│     - Name: "ChaosHost"                          │
│     - Password: "12345678"                       │
│  4. Game auto-starts local server                │
│  5. Waits for friends to join                    │
│                                                  │
│  ┌────────────────────────────────────┐         │
│  │  Local Server (UDP Port 7777)      │         │
│  │  - Broadcasts: "I'm here!"         │◄────┐   │
│  │  - Listens for join requests       │     │   │
│  │  - Manages game state              │     │   │
│  │  - Sends updates to all clients    │─────┤   │
│  └────────────────────────────────────┘     │   │
└─────────────────────────────────────────────┼───┘
                                              │
                    ┌─────────────────────────┼─────────────────────────┐
                    │                         │                         │
              ┌─────▼────┐             ┌──────▼──────┐           ┌─────▼────┐
              │ CLIENT 1 │             │  CLIENT 2   │           │ CLIENT 3 │
              │          │             │             │           │          │
              │ 1. Connect│             │ 1. Connect  │           │ 1.Connect│
              │    to     │             │    to       │           │   to     │
              │   hotspot │             │   hotspot   │           │  hotspot │
              │          │             │             │           │          │
              │ 2. Open  │             │ 2. Open     │           │ 2. Open  │
              │   game   │             │   game      │           │  game    │
              │          │             │             │           │          │
              │ 3. Auto  │             │ 3. Auto     │           │ 3. Auto  │
              │  discover│─────────────│  discover   │───────────│ discover │
              │   host   │   ──────────►   host      │  ────────►  host    │
              │          │             │             │           │          │
              │ 4. Tap   │             │ 4. Tap      │           │ 4. Tap   │
              │  "Join"  │             │  "Join"     │           │ "Join"   │
              └──────────┘             └─────────────┘           └──────────┘
```

## STEP-BY-STEP INSTRUCTIONS

### FOR HOST (Player 1)

#### Step 1: Enable Hotspot
**Android:**
1. Open Settings
2. Tap "Network & Internet" or "Connections"
3. Tap "Hotspot & Tethering"
4. Tap "Wi-Fi Hotspot"
5. Configure:
   - Hotspot name: Any name (e.g., "ChaosGame")
   - Security: WPA2 PSK
   - Password: Any password (e.g., "12345678")
6. Toggle ON

**iPhone (Personal Hotspot):**
1. Settings > Personal Hotspot
2. Toggle "Allow Others to Join" ON
3. Note the Wi-Fi Password

#### Step 2: Open Game
1. Launch Chaos Run
2. Tap "Create Match"
3. Enter room name (optional)
4. Tap "Create"
5. Game shows: "Waiting for players..."

#### Step 3: Start Match
1. Wait for all players to join
2. Tap "Ready"
3. When all ready, tap "Start Match"

---

### FOR CLIENTS (Players 2-5)

#### Step 1: Connect to Hotspot
**Android:**
1. Open Settings
2. Tap "Wi-Fi"
3. Find host's hotspot name
4. Tap to connect
5. Enter password
6. Wait for "Connected"

**iPhone:**
1. Settings > Wi-Fi
2. Find host's hotspot
3. Tap and enter password

#### Step 2: Open Game
1. Launch Chaos Run
2. Tap "Join Match"
3. Game automatically scans for hosts
4. Wait 2-3 seconds for discovery

#### Step 3: Join Room
1. Server list shows available rooms
2. Tap the host's room
3. Tap "Join"
4. Enter password if required
5. Wait in lobby

#### Step 4: Ready Up
1. Tap "Ready" when in lobby
2. Wait for host to start match

---

## NETWORK DIAGRAM

```
Local Network (Hotspot)
├── Host: 192.168.43.1 (typical Android hotspot IP)
├── Client 1: 192.168.43.x
├── Client 2: 192.168.43.x
├── Client 3: 192.168.43.x
└── Client 4: 192.168.43.x

All devices communicate via:
- UDP Port 7777: Server discovery broadcast
- UDP Port 7778: Server response
- UDP Port 7779: Game data
```

## TROUBLESHOOTING

### "No servers found"
**Checklist:**
- [ ] Are ALL devices connected to the SAME hotspot?
- [ ] Is the host's hotspot actually ON?
- [ ] Did you wait at least 5 seconds for discovery?
- [ ] Try tapping "Refresh" in server browser
- [ ] Check if firewall is blocking UDP port 7777

### "Connection failed"
**Checklist:**
- [ ] Is the host still in the lobby?
- [ ] Is the room full? (max 5 players)
- [ ] Is the password correct?
- [ ] Try leaving and rejoining
- [ ] Restart both game instances

### "Players not syncing"
**Checklist:**
- [ ] Check WiFi signal strength
- [ ] Move closer to host device
- [ ] Close other apps using network
- [ ] Check if host device is overheating

### "Game crashes on join"
**Checklist:**
- [ ] Clear game cache
- [ ] Reinstall APK
- [ ] Check device has enough RAM (min 2GB)
- [ ] Close background apps

---

## PERFORMANCE TIPS

### For Best Experience:
1. **Host device should be mid-range or better**
   - Handles server + game simultaneously
   - Minimum: Snapdragon 600 series or equivalent

2. **Keep devices close together**
   - Within 5 meters for best signal
   - Avoid walls between devices

3. **Close background apps**
   - Especially apps using network
   - Streaming apps, downloads, etc.

4. **Use 2.4GHz hotspot**
   - Better range than 5GHz
   - More stable for gaming

5. **Keep devices charged**
   - Hotspot drains battery fast
   - Use power bank if playing long sessions

---

## SECURITY NOTES

- No personal data transmitted
- No internet connection required
- All data stays on local network
- Room password prevents unauthorized joins
- Kick system for problematic players
- Movement validation prevents cheating

---

## BANDWIDTH REQUIREMENTS

| Players | Bandwidth | Latency Target |
|---------|-----------|----------------|
| 2 | ~50 KB/s | < 50ms |
| 3 | ~75 KB/s | < 50ms |
| 4 | ~100 KB/s | < 75ms |
| 5 | ~125 KB/s | < 75ms |

**Note:** These are very low requirements. Any modern hotspot can handle this easily.

---

## COMPATIBLE DEVICES

### Minimum Requirements:
- Android 10+ (API 29)
- 2GB RAM
- WiFi capability
- 100MB free storage

### Recommended:
- Android 12+ (API 32)
- 4GB RAM
- Snapdragon 700+ series
- 200MB free storage

### Tested On:
- Samsung Galaxy A series
- Xiaomi Redmi series
- Realme series
- OnePlus devices
- Google Pixel devices
