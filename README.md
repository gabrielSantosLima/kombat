<div align="center">

<img src="icon.png" alt="KOMBAT" width="128" />

# KOMBAT

A tModLoader mod for Terraria that adds an item to spawn and control enemies, letting the player stage fights between them.

[![Release](https://img.shields.io/github/v/release/gabrielSantosLima/kombat?label=release)](https://github.com/gabrielSantosLima/kombat/releases)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

[English](README.md) | [Português (Brasil)](README.pt-BR.md) | [Español](README.es.md)

</div>

KOMBAT is a work-in-progress tModLoader mod for Terraria. Its planned first feature is an item that spawns and controls enemies, letting the player stage fights between them. The mod is not published yet.

## Requirements

- Terraria with tModLoader installed (Steam version).
- For development: the .NET SDK required by your tModLoader version.
- tModLoader must be closed while building the mod.

## Getting started

1. Install Terraria and tModLoader.
2. Clone this repository into the tModLoader `ModSources` folder (on Windows, usually `Documents/My Games/Terraria/tModLoader/ModSources`):

   ```bash
   git clone https://github.com/gabrielSantosLima/kombat.git "<tModLoader ModSources>/kombat"
   ```

3. Build the mod with the command below, or use tModLoader's Mod Sources menu (Build + Reload):

   ```bash
   dotnet build -c Release
   ```

4. Enable KOMBAT in tModLoader's mod list.

## Development

```bash
dotnet build -c Release
```

Close tModLoader before building; the packaging step fails while the mod is loaded. This project uses `release-only`: the build is a local check, not a CI gate.

## Releasing

Releases are cut through the `Release` GitHub Actions workflow (`workflow_dispatch`). It creates the tag and the GitHub release. The first release is `v0.1.0`.

```bash
gh workflow run release.yml -f bump=minor -f summary="Initial release"
```

Use `-f bump=patch` (or another bump) for later releases. Publishing to the Steam Workshop is done separately through tModLoader's in-game publish flow.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
