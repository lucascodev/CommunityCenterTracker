# Community Center Tracker

![Community Center Tracker](docs/images/banner.png)

A [Stardew Valley](https://www.stardewvalley.net/) 1.6 mod that shows everything you still need to deliver to the Community Center, grouped by room and bundle.

*[Leia em português](README.pt-BR.md)*

## Features

- One tab per room, showing how many bundles are already complete.
- Each pending bundle in a card with its in-game color, a progress bar and "X left" or "Pick X of Y".
- Missing items with the game icon, required quantity and minimum quality star.
- Items you can already deliver get a green slot. Hover an item to see how many you have in your inventory.
- Vault gold bundles, compared against your current gold.
- Works with remixed bundles, because it reads the bundle data from your save instead of a hardcoded list.

The Missing Bundle from the abandoned JojaMart is not included. If you chose the Joja route, the menu tells you there is nothing left to deliver.

## Requirements

- Stardew Valley 1.6
- [SMAPI](https://smapi.io/) 4.0 or later

## Installation

1. Install SMAPI.
2. Download the mod from CurseForge or from the [releases page](https://github.com/lucascodev/CommunityCenterTracker/releases).
3. Unzip it into your `Mods` folder, so you end up with `Mods/CommunityCenterTracker/manifest.json`.
4. Launch the game through SMAPI.

## Usage

Press `F6` in game to open or close the tracker.

| Action | Keyboard / mouse | Controller |
| --- | --- | --- |
| Switch room | Left / Right arrows | LB / RB |
| Scroll | Mouse wheel or Up / Down arrows | — |
| Item details | Hover the item | — |

## Configuration

SMAPI creates `config.json` in the mod folder the first time you run the game with the mod installed.

| Setting | Default | Description |
| --- | --- | --- |
| `ToggleKey` | `F6` | Key that opens and closes the tracker. Accepts any [SMAPI keybind](https://stardewvalleywiki.com/Modding:Player_Guide/Key_Bindings), including combinations like `LeftShift + F6`. |

## Translations

Available in English and Portuguese. To add a language, copy [`i18n/default.json`](i18n/default.json) to `i18n/<locale>.json` (for example `i18n/es.json`), translate the values, and open a pull request. See [CONTRIBUTING.md](CONTRIBUTING.md).

## Building from source

You need the .NET SDK 6 or later, plus Stardew Valley 1.6 and SMAPI 4 installed locally. The build references the game's assemblies, so it cannot run without the game.

```bash
git clone https://github.com/lucascodev/CommunityCenterTracker.git
cd CommunityCenterTracker
dotnet build
```

[`Pathoschild.Stardew.ModBuildConfig`](https://www.nuget.org/packages/Pathoschild.Stardew.ModBuildConfig) finds your game folder and copies the mod into `Mods/`. If the game is installed in a non-standard path, set `GamePath` in the `.csproj`.

`dotnet build -c Release` also creates the release zip in `bin/Release/net6.0/`.

### Project structure

| Layer | Responsibility |
| --- | --- |
| `Domain` | `Bundle` and `BundleIngredient` entities, with no dependency on the game |
| `Application` | `GetCommunityCenterProgress` use case, ports and DTOs |
| `Infrastructure` | Reads game state and parses `Data/Bundles` |
| `Presentation` | View models, the menu, drawing components (tabs, cards, slots) and config |

## Reporting bugs

Open an [issue](https://github.com/lucascodev/CommunityCenterTracker/issues) and include your SMAPI log. Upload it at [smapi.io/log](https://smapi.io/log) and paste the link.

## License

[MIT](LICENSE)
