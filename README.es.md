<div align="center">

<img src="icon.png" alt="KOMBAT" width="128" />

# KOMBAT

Un mod de tModLoader para Terraria que añade un objeto para invocar y controlar enemigos, permitiendo al jugador organizar peleas entre ellos.

[![Release](https://img.shields.io/github/v/release/gabrielSantosLima/kombat?label=release)](https://github.com/gabrielSantosLima/kombat/releases)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

[English](README.md) | [Português (Brasil)](README.pt-BR.md) | [Español](README.es.md)

</div>

KOMBAT es un mod de tModLoader para Terraria en desarrollo. Su primera función planeada es un objeto que invoca y controla enemigos, permitiendo al jugador organizar peleas entre ellos. El mod aún no está publicado.

## Requisitos

- Terraria con tModLoader instalado (versión de Steam).
- Para desarrollo: el SDK de .NET requerido por tu versión de tModLoader.
- tModLoader debe estar cerrado mientras se compila el mod.

## Primeros pasos

1. Instala Terraria y tModLoader.
2. Clona este repositorio en la carpeta `ModSources` de tModLoader (en Windows, normalmente `Documents/My Games/Terraria/tModLoader/ModSources`):

   ```bash
   git clone https://github.com/gabrielSantosLima/kombat.git "<tModLoader ModSources>/kombat"
   ```

3. Compila el mod con el comando de abajo o usa el menú Mod Sources de tModLoader (Build + Reload):

   ```bash
   dotnet build -c Release
   ```

4. Activa KOMBAT en la lista de mods de tModLoader.

## Desarrollo

```bash
dotnet build -c Release
```

Cierra tModLoader antes de compilar; el paso de empaquetado falla mientras el mod está cargado. Este proyecto usa `release-only`: la compilación es una comprobación local, no una puerta de CI.

## Lanzamientos

Los lanzamientos se hacen mediante el workflow `Release` de GitHub Actions (`workflow_dispatch`). Crea la etiqueta y el release en GitHub. El primer lanzamiento es `v0.1.0`.

```bash
gh workflow run release.yml -f bump=minor -f summary="Initial release"
```

Usa `-f bump=patch` (u otro tipo de bump) en los lanzamientos siguientes. La publicación en Steam Workshop se hace por separado mediante el flujo de publicación de tModLoader en el juego.

## Licencia

Este proyecto está licenciado bajo la licencia MIT. Consulta el archivo [LICENSE](LICENSE) para más detalles.
