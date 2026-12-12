# Contributing

Thanks for wanting to help. Bug reports, translations and pull requests are all welcome.

## Reporting a bug

Open an [issue](https://github.com/lucascodev/CommunityCenterTracker/issues) with:

- What you did, what you expected and what happened.
- Your SMAPI log, uploaded at [smapi.io/log](https://smapi.io/log). Paste the link, not the whole log.
- Whether you use remixed bundles or other mods that change the Community Center.

## Adding a translation

1. Copy `i18n/default.json` to `i18n/<locale>.json`. Use the [locale codes SMAPI uses](https://stardewvalleywiki.com/Modding:Modder_Guide/APIs/Translation#i18n_folder), such as `de`, `es`, `fr`, `ja` or `zh`.
2. Translate the values. Keep the keys and `{{tokens}}` as they are.
3. Open a pull request.

## Development setup

You need the .NET SDK 6 or later, plus Stardew Valley 1.6 and SMAPI 4 installed locally.

```bash
dotnet build
```

The build copies the mod into your game's `Mods/` folder. Launch the game through SMAPI to test it.

## Pull requests

- Keep each pull request to one change.
- Follow the existing layer split: `Domain` and `Application` must not reference Stardew Valley or SMAPI types; game access goes through the ports in `Application/Ports` and is implemented in `Infrastructure`.
- Put user-facing text in `i18n/default.json` and `i18n/pt.json` instead of hardcoding it.
- Describe how you tested the change in game.

## Releasing (maintainers)

1. Update `Version` in both `manifest.json` and `CommunityCenterTracker.csproj`. They must match.
2. Move the entries under the new version in `CHANGELOG.md` and set the date.
3. Run `dotnet build -c Release`. The zip is created at `bin/Release/net6.0/CommunityCenterTracker <version>.zip`.
4. Create a GitHub release tagged `v<version>` and attach the zip.
5. Upload the same zip to CurseForge, with the changelog entry as the file's release notes.
