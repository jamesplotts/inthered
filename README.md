# In The Red

A Railroader 0.6+ mod that monitors each locomotive's fuel and water levels and highlights its name in the Engine Roster:

![Engine Roster with low fuel/water highlights](docs/roster.jpg)

- **Yellow** when fuel or water drops below 20%
- **Red** when fuel or water drops below 10%
- **Normal** otherwise

Works for steam locomotives (checks both coal/fuel and water on the tender or tank locomotive) and diesel locomotives (checks diesel fuel).

## Requirements

- Railroader 0.6+ with **Preferences > Features > Experimental > Allow Unsafe DLL Mods** enabled.

## Install

1. Install with [Switchyard](https://github.com/jamesplotts/switchyard), or unzip `InTheRed_<version>.zip` into `Documents/Railroader/Mods/`.
2. Enable **In The Red** on the main menu's **Mods** screen.

## Changelog

### 0.1.1 (2026-12-27)
- Apply TextMeshPro `<color>` rich-text styling in addition to `nameLabel.color` so the highlight shows regardless of TMP/UI color overrides.
- Match the game's `CalculateMaximumCapacity` and `<= 20%` / `<= 10%` thresholds so colors align with the game's low-fuel/water notices.

### 0.1.0 (2026-12-27)
- Initial release: highlights locomotive names in the Engine Roster yellow below 20% fuel/water and red below 10%.
