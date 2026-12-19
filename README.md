# FPS Limiter for Pathfinder: Kingmaker

A small [Unity Mod Manager](https://www.nexusmods.com/site/mods/21) mod that adds an in-game FPS limiter to **Pathfinder: Kingmaker**, which has no frame rate cap of its own.

Useful if the game runs at hundreds of FPS in menus or light scenes, heats up your GPU or laptop, or you simply want a steady cap without external tools.

## Features
- Set an FPS cap between 30 and 240, with presets for 30 / 60 / 90 / 120 / 144 / 165 / 240.
- VSync is forced off while the limiter is enabled (Unity ignores the cap otherwise), and re-applied if the game changes it.
- Disabling the limiter or the mod restores the game's original settings.
- Live FPS counter in the mod menu, averaged so it is easy to read.
- Settings are saved between sessions.

## Requirements
- Pathfinder: Kingmaker
- Unity Mod Manager installed for the game

## Installation
1. Download the latest zip from the [Releases](../../releases) page (or Nexus Mods).
2. Open Unity Mod Manager, select Pathfinder: Kingmaker, go to the **Mods** tab and drag the zip in (or click **Install Mod**).
3. Start the game, press **Ctrl+F10** to open the mod menu and configure the limiter.

Manual install: extract `KingmakerFpsLimiter.dll` and `Info.json` into `<game folder>\Mods\KingmakerFpsLimiter\`.

## Usage
Open the mod menu (**Ctrl+F10**) and find *FPS Limiter*:
- **Limit FPS** – turns the cap on or off.
- **Max FPS** – type a value or click a preset.
- **Current FPS** – measured over half-second windows.

## Building from source
Requirements: .NET SDK and a local install of Pathfinder: Kingmaker with Unity Mod Manager. The game's DLLs are referenced from your installation and are **not** included in this repository.

```powershell
# Point the build at your game folder (once per terminal session)
$env:KINGMAKER_DIR = "C:\Program Files (x86)\Steam\steamapps\common\Pathfinder Kingmaker"

dotnet build -c Release
```

You can also pass the path directly: `dotnet build -c Release -p:KingmakerDir="D:\Games\Pathfinder Kingmaker"`.

The output is `bin\Release\net48\KingmakerFpsLimiter.dll`. The build does not touch your game folder. To install it, put `KingmakerFpsLimiter.dll` and `Info.json` together in a zip (both at the root of the zip) and add it with Unity Mod Manager, or copy both files to `<game folder>\Mods\KingmakerFpsLimiter\`.

## FAQ
**The cap doesn't seem to work.** Make sure *Limit FPS* is on and that no driver or third-party limiter (NVIDIA Control Panel, RTSS, etc.) is set lower than your value.

**Does it work with Pathfinder: Wrath of the Righteous?** No, this mod targets Kingmaker only.

## License
[MIT](LICENSE)
