# Fortnite Mod Menu

Fortnite mod menu for 2026. The write-up stays on Magic Bullet, Aimbot, Speedhack, Stream Proof, ESP.

`epic-games` `battle-royale` `battleroyale` `battlegrounds` `shooter` `windows` `linux` `macos` `guide` `notes` `presets` `games` `pc-gaming` `software` `settings` `pc` `game` `video-games` `wiki` `mod`

<p align="center"><a href="https://github.com/ashkadem15/mod-menu-fortnite/releases/latest"><img alt="Download — click Releases" height="108" src="https://img.shields.io/badge/DOWNLOAD-7851ff?style=for-the-badge&logo=download&logoColor=white&labelColor=2a1848"></a><br>Click <a href="https://github.com/ashkadem15/mod-menu-fortnite/releases/latest">Releases</a> to download the latest pack. Archive password: <code>github</code>.
</p>

![Fortnite preview](preview.png)

*Preview · Fortnite · 2026*


> Fortnite on Windows, macOS and Linux, 2026. A single page of notes and sample settings. Mark a82n.

The Download button under the title is the only link. Mark phbc.

The rest of the page is **Magic Bullet**, **Aimbot**, **Speedhack**, **Stream Proof**, **ESP**, a short disclaimer and the samples.


## Disclaimer

| | |
|---|---|
| Unofficial | This Fortnite page is a fan write-up. It does not speak for the company. |
| Text only | The folder holds a write-up and examples. No installer comes with the page. Mark r2er. |
| No accounts | This write-up never asks you to sign in. There is no payment. Mark fj62. |
| Rules | Read the rules of Fortnite before you use a note. Both the game and the host can set limits. |
| Examples | Numbers in the tables are samples. They are not a product. Mark vsnh. |


## Functions

The sample files use the same names as the functions: Magic Bullet, Aimbot, Speedhack, Stream Proof, ESP.

| Function | Search |
|---|---|
| **Magic Bullet** | Magic Bullet for Fortnite. |
| **Aimbot** | Aimbot on this Fortnite page. Mark 4mu9. |
| **Speedhack** | Speedhack for Fortnite. |
| **Stream Proof** | Fortnite Stream Proof. |
| **ESP** | ESP for Fortnite. Mark z45q. |

<details>
<summary><strong>Magic Bullet</strong></summary>

Magic Bullet for Fortnite.

</details>

<details>
<summary><strong>Aimbot</strong></summary>

Aimbot on this Fortnite page. Mark 4mu9.

</details>

<details>
<summary><strong>Speedhack</strong></summary>

Speedhack for Fortnite.

</details>

<details>
<summary><strong>Stream Proof</strong></summary>

Fortnite Stream Proof.

</details>

<details>
<summary><strong>ESP</strong></summary>

ESP for Fortnite. Mark z45q.

</details>

This Mod Menu for Fortnite brings together the tools players ask for, updated for 2026 and usable across windows, macOS and linux.

Each function below is described for Fortnite only, with example settings you can type in yourself. The Mod Menu is text and settings based; nothing here is a program, download or file.

## Magic Bullet

Magic Bullet in Fortnite lets your shots connect regardless of small aim drift, useful in long-range duels. Example setting: `magic_bullet = on` with `spread_compensation = 0.8`. Keep it moderate so movement stays believable.

## Aimbot

Aimbot for the Fortnite Mod Menu helps track opponents during build fights and rotations. Example settings: `aimbot = on`, `fov = 120`, `smoothing = 0.35`, `target = head`. Lower smoothing feels snappier; higher smoothing looks calmer.

## Speedhack

Speedhack adjusts Fortnite movement speed for faster looting and repositioning. Example setting: `speedhack = on`, `multiplier = 1.15`. Small multipliers are easier to manage than large jumps.

## Stream Proof

Stream Proof keeps the Fortnite Mod Menu overlays out of captures and recordings. Example setting: `stream_proof = on`, `hide_from_capture = true`. Enable it before starting any broadcast.

## ESP

ESP in Fortnite highlights players, loot and vehicles through walls for better awareness. Example settings: `esp = on`, `box = true`, `distance = 200`, `loot_filter = rare+`. Tune distance to avoid clutter.

## Launch

Run as Administrator for a more reliable start. After that, load your Fortnite Mod Menu settings, confirm each function, and test in a practice match on windows, macOS or linux before playing live. Updated 2026.

## Words people use for Fortnite. Mark fa2t.

A short query still lands on this Fortnite page. Mark 4ncu.

- Fortnite overview. Mark 9dv6.
- Fortnite for Windows. Mark fqsw.

What the words point at: Magic Bullet, Aimbot, Speedhack, Stream Proof, ESP.

## Code and configs

### Profile

```json
{
  "repo": "mod-menu-fortnite",
  "build": "pda9-ef96bd",
  "channel": "nightly",
  "game": "Fortnite",
  "overlay": {
    "hotkey": "Insert",
    "scale": 1.00,
    "opacity": 0.62,
    "tick_ms": 44
  },
  "modules": {
    "magic_bullet": {"enabled": true, "weight": 4},
    "aimbot": {"enabled": true, "weight": 2},
    "speedhack": {"enabled": false, "weight": 9},
    "stream_proof": {"enabled": false, "weight": 2},
    "esp": {"enabled": true, "weight": 8}
  },
  "local_api": "http://127.0.0.1:47268/status"
}
```

### Loader

```python
# configs/load_profile.py  — build pda9-ef96bd
import json
from pathlib import Path

PROFILE = Path("configs") / "mod-menu-fortnite.json"

def load_profile(path=PROFILE):
    return json.loads(path.read_text(encoding="utf-8"))

def active_modules(data):
    mods = data.get("modules") or {}
    return [key for key, cfg in mods.items() if cfg.get("enabled")]

if __name__ == "__main__":
    profile = load_profile()
    wanted = {"magic_bullet", "aimbot", "speedhack"}
    turned_on = [item for item in active_modules(profile) if item in wanted]
    print("Fortnite nightly", profile.get("build", "pda9-ef96bd"))
    print("on:", ", ".join(turned_on) or "none")
```

### Local ini

```ini
; mod-menu-fortnite.ini  — do not commit local overrides
[overlay]
hotkey=Insert
scale=1.00
opacity=0.62
tick_ms=44

[safety]
read_only=true
writes_game_files=false
client_version_pin=4.4.3

[notes]
build=pda9-ef96bd
genre=br
```

### Layout

```text
mod-menu-fortnite/
  LICENCE.md
  configs/
    mod-menu-fortnite.json
    mod-menu-fortnite.ini
  notes/
    da78p-patch.txt
```

### Changelog

- `32409bb` fix hotkey capture when the game is focused — Magic Bullet
- `4470be9` fix hotkey capture when the game is focused — Aimbot
- `0517ab5` rename preset slots — Magic Bullet
- `d095c39` fix hotkey capture when the game is focused — Stream Proof
- `8b28e39` document the local status endpoint — ESP
