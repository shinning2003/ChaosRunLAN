# Chaos Run - Asset Requirements

## SPRITES NEEDED

### Characters (10 characters × 4 frames each = 40 sprites)
| Character | Idle | Run (2 frames) | Jump | Slide |
|-----------|------|----------------|------|-------|
| Dash | dash_idle | dash_run_1, dash_run_2 | dash_jump | dash_slide |
| Bounce | bounce_idle | bounce_run_1, bounce_run_2 | bounce_jump | bounce_slide |
| Tank | tank_idle | tank_run_1, tank_run_2 | tank_jump | tank_slide |
| Swift | swift_idle | swift_run_1, swift_run_2 | swift_jump | swift_slide |
| Ghost | ghost_idle | ghost_run_1, ghost_run_2 | ghost_jump | ghost_slide |
| Spark | spark_idle | spark_run_1, spark_run_2 | spark_jump | spark_slide |
| Frost | frost_idle | frost_run_1, frost_run_2 | frost_jump | frost_slide |
| Blaze | blaze_idle | blaze_run_1, blaze_run_2 | blaze_jump | blaze_slide |
| Shadow | shadow_idle | shadow_run_1, shadow_run_2 | shadow_jump | shadow_slide |
| Nova | nova_idle | nova_run_1, nova_run_2 | nova_jump | nova_slide |

**Size:** 64×64 pixels per sprite
**Format:** PNG with transparency
**Style:** Cartoon, colorful, arcade

### UI Sprites
| Asset | Size | Description |
|-------|------|-------------|
| joystick_base | 128×128 | Circular joystick base |
| joystick_handle | 64×64 | Joystick knob |
| btn_jump | 80×80 | Jump button icon |
| btn_slide | 80×80 | Slide button icon |
| btn_dash | 80×80 | Dash button icon |
| btn_pause | 64×64 | Pause button icon |
| btn_emote | 64×64 | Emote button icon |
| health_bar_bg | 200×20 | Health bar background |
| health_bar_fill | 200×20 | Health bar fill (green) |
| health_bar_fill_low | 200×20 | Health bar fill (red) |
| logo | 512×256 | Game logo |
| background_menu | 1920×1080 | Menu background |
| background_game | 1920×1080 | Game background |

### Ability Icons (25 icons)
| Icon | Size | Description |
|------|------|-------------|
| icon_fireball | 64×64 | Fireball |
| icon_freeze | 64×64 | Freeze trap |
| icon_speed | 64×64 | Speed boost |
| icon_clone | 64×64 | Clone |
| icon_shield | 64×64 | Shield |
| icon_teleport | 64×64 | Teleport |
| icon_tornado | 64×64 | Tornado |
| icon_emp | 64×64 | EMP blast |
| icon_rocket | 64×64 | Rocket punch |
| icon_laser | 64×64 | Laser |
| icon_gravity | 64×64 | Gravity flip |
| icon_time | 64×64 | Time slow |
| icon_drone | 64×64 | Drone strike |
| icon_shockwave | 64×64 | Shockwave |
| icon_mine | 64×64 | Trap mine |
| icon_glue | 64×64 | Sticky glue |
| icon_poison | 64×64 | Poison cloud |
| icon_thunder | 64×64 | Thunder strike |
| icon_superjump | 64×64 | Super jump |
| icon_dashslash | 64×64 | Dash slash |
| icon_smoke | 64×64 | Smoke bomb |
| icon_rage | 64×64 | Rage mode |
| icon_magnet | 64×64 | Magnetic pull |
| icon_icewall | 64×64 | Ice wall |
| icon_missile | 64×64 | Homing missile |

### Emote Icons (12 icons)
laugh, cry, angry, heart, thumbsup, thumbsdown, dance, sleep, flex, confused, gg, noob

### Map Tiles (per map theme)
| Tile | Size | Count |
|------|------|-------|
| ground | 64×64 | 4 variants |
| platform | 64×32 | 3 variants |
| wall | 32×64 | 2 variants |
| background | 256×256 | 4 variants |
| decoration | varied | 8+ per map |

---

## AUDIO NEEDED

### Music (3-5 tracks)
| Track | Duration | Style |
|-------|----------|-------|
| menu_music | 2:00 | Upbeat, fun, looping |
| game_music_fast | 2:00 | Fast-paced, energetic |
| game_music_chill | 2:00 | Relaxed, atmospheric |
| victory_music | 0:30 | Triumphant, celebratory |
| defeat_music | 0:15 | Sad, comedic |

**Format:** OGG Vorbis (compressed)
**Sample Rate:** 44100 Hz
**Bitrate:** 128 kbps

### Sound Effects (30+ sounds)
| Sound | Duration | Description |
|-------|----------|-------------|
| sfx_jump | 0.1s | Jump sound |
| sfx_double_jump | 0.15s | Double jump |
| sfx_wall_jump | 0.1s | Wall jump |
| sfx_slide | 0.2s | Slide sound |
| sfx_dash | 0.15s | Dash sound |
| sfx_land | 0.1s | Landing sound |
| sfx_hit | 0.1s | Hit/damage sound |
| sfx_death | 0.5s | Death sound |
| sfx_coin | 0.1s | Coin pickup |
| sfx_powerup | 0.2s | Power-up pickup |
| sfx_fireball | 0.2s | Fireball launch |
| sfx_explosion | 0.3s | Explosion |
| sfx_freeze | 0.2s | Freeze effect |
| sfx_teleport | 0.15s | Teleport sound |
| sfx_shield | 0.2s | Shield activate |
| sfx_countdown | 0.1s | Countdown beep |
| sfx_go | 0.2s | Match start |
| sfx_victory | 0.5s | Victory fanfare |
| sfx_defeat | 0.3s | Defeat sound |
| sfx_emote | 0.2s | Emote sound |
| sfx_button | 0.05s | UI button click |
| sfx_hover | 0.05s | UI hover sound |
| sfx_boost | 0.2s | Boost pad sound |
| sfx_trap | 0.2s | Trap trigger |
| sfx_falling | 0.3s | Falling platform |
| sfx_whoosh | 0.1s | Fast movement |
| sfx_crash | 0.3s | Collision |
| sfx_crowd_cheer | 1.0s | Crowd cheering |
| sfx_crowd_boo | 1.0s | Crowd booing |

**Format:** WAV or OGG
**Sample Rate:** 22050 Hz (SFX), 44100 Hz (music)

---

## FONTS NEEDED

| Font | Usage | Style |
|------|-------|-------|
| Main font | UI text, scores | Bold, readable, cartoon |
| Title font | Headers, logos | Fun, stylized |
| Number font | Timer, scores | Monospace, clear |

**Recommended free fonts:**
- Bangers (Google Fonts)
- Fredoka One (Google Fonts)
- Press Start 2P (Google Fonts)
- Roboto (Google Fonts)

---

## PARTICLE EFFECTS NEEDED

| Effect | Description |
|--------|-------------|
| run_dust | Dust trail while running |
| jump_sparkle | Sparkles on jump |
| land_impact | Impact on landing |
| dash_trail | Trail during dash |
| slide_sparks | Sparks during slide |
| hit_flash | Flash on damage |
| death_explosion | Explosion on death |
| fireball_trail | Fire trail for fireball |
| freeze_aura | Ice aura for freeze |
| shield_glow | Shield glow effect |
| teleport_flash | Flash on teleport |
| speed_trail | Speed lines for boost |
| coin_sparkle | Sparkle on coin pickup |
| boost_glow | Glow on boost pad |
| explosion | Generic explosion |

---

## COLOR PALETTE

### Characters
| Character | Primary | Secondary | Accent |
|-----------|---------|-----------|--------|
| Dash | #FF4444 | #FFFFFF | #FFAA00 |
| Bounce | #44AAFF | #FFFFFF | #00FFAA |
| Tank | #888888 | #444444 | #FFAA00 |
| Swift | #00FF88 | #FFFFFF | #FF44AA |
| Ghost | #AAAAFF | #6666AA | #FFFFFF |
| Spark | #FFDD00 | #FFAA00 | #FFFFFF |
| Frost | #88DDFF | #FFFFFF | #4488FF |
| Blaze | #FF6600 | #FFAA00 | #FF0000 |
| Shadow | #444466 | #222233 | #8844FF |
| Nova | #FF44AA | #AA44FF | #44AAFF |

### UI
| Element | Color |
|---------|-------|
| Primary button | #4CAF50 |
| Secondary button | #2196F3 |
| Danger button | #F44336 |
| Background | #1A1A2E |
| Panel | #16213E |
| Text | #EEEEEE |
| Accent | #FFD700 |
| Health high | #4CAF50 |
| Health medium | #FF9800 |
| Health low | #F44336 |

---

## RECOMMENDED ASSET SOURCES

### Free
- Kenney.nl (game assets, CC0)
- OpenGameArt.org (free game assets)
- itch.io (free assets section)
- Google Fonts (free fonts)
- Freesound.org (free sound effects)

### Paid (optional)
- Unity Asset Store
- GraphicRiver
- AudioJungle

---

## SPRITE IMPORT SETTINGS

```
Texture Type: Sprite (2D and UI)
Sprite Mode: Single
Pixels Per Unit: 64
Filter Mode: Point (no filter) for pixel art, Bilinear for smooth
Compression: None (for pixel art), Normal Quality for smooth
Generate Mip Maps: Unchecked
sRGB (Color Texture): Checked
```

---

## AUDIO IMPORT SETTINGS

```
Force to Mono: Checked (for SFX)
Load Type: Decompress On Load (for short SFX), Compressed In Memory (for music)
Preload Audio Data: Checked (for SFX), Unchecked (for music)
```
