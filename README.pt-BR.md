<div align="center">

<img src="icon.png" alt="KOMBAT" width="128" />

# KOMBAT

Um mod de tModLoader para Terraria que adiciona um item para invocar e controlar inimigos, permitindo ao jogador organizar lutas entre eles.

[![Release](https://img.shields.io/github/v/release/gabrielSantosLima/kombat?label=release)](https://github.com/gabrielSantosLima/kombat/releases)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

[English](README.md) | [Português (Brasil)](README.pt-BR.md) | [Español](README.es.md)

</div>

KOMBAT é um mod de tModLoader para Terraria em desenvolvimento. O primeiro recurso planejado é um item que invoca e controla inimigos, permitindo ao jogador organizar lutas entre eles. O mod ainda não foi publicado.

## Requisitos

- Terraria com tModLoader instalado (versão da Steam).
- Para desenvolvimento: o .NET SDK exigido pela sua versão do tModLoader.
- O tModLoader deve estar fechado durante o build do mod.

## Começando

1. Instale Terraria e tModLoader.
2. Clone este repositório na pasta `ModSources` do tModLoader (no Windows, normalmente `Documents/My Games/Terraria/tModLoader/ModSources`):

   ```bash
   git clone https://github.com/gabrielSantosLima/kombat.git "<tModLoader ModSources>/kombat"
   ```

3. Compile o mod com o comando abaixo ou use o menu Mod Sources do tModLoader (Build + Reload):

   ```bash
   dotnet build -c Release
   ```

4. Ative KOMBAT na lista de mods do tModLoader.

## Desenvolvimento

```bash
dotnet build -c Release
```

Feche o tModLoader antes de compilar; a etapa de empacotamento falha enquanto o mod está carregado. Este projeto usa `release-only`: o build é um check local, não um gate de CI.

## Lançamentos

Os lançamentos são feitos pelo workflow `Release` do GitHub Actions (`workflow_dispatch`). Ele cria a tag e o release no GitHub. O primeiro lançamento é `v0.1.0`.

```bash
gh workflow run release.yml -f bump=minor -f summary="Initial release"
```

Use `-f bump=patch` (ou outro tipo de bump) nos lançamentos seguintes. A publicação na Steam Workshop é feita separadamente pelo fluxo de publicação do tModLoader no jogo.

## Licença

Este projeto está licenciado sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para detalhes.
