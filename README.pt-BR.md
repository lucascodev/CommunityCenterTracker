# Community Center Tracker

![Community Center Tracker](docs/images/banner.png)

Mod para [Stardew Valley](https://www.stardewvalley.net/) 1.6 que mostra tudo o que ainda falta entregar no Centro Comunitário, agrupado por sala e por pacote.

*[Read in English](README.md)*

## O que mostra

- Uma aba por sala, com quantos pacotes já foram concluídos.
- Cada pacote pendente em um cartão com a cor do pacote no jogo, barra de progresso e "faltam X" ou "escolha X de Y".
- Os itens que faltam com o ícone do jogo, a quantidade e a estrela de qualidade mínima.
- Itens que você já pode entregar ficam com o quadrado verde. Passando o mouse aparece quanto você tem no inventário.
- Pacotes de dinheiro do Cofre, comparando com o seu ouro atual.
- Funciona com os pacotes remixados, porque lê os dados do save e não uma lista fixa.

O Pacote Perdido do antigo JojaMart fica de fora. Se você escolheu a rota da Joja, o menu avisa que não há mais nada para entregar.

## Requisitos

- Stardew Valley 1.6
- [SMAPI](https://smapi.io/) 4.0 ou superior

## Instalação

1. Instale o SMAPI.
2. Baixe o mod no CurseForge ou na [página de releases](https://github.com/lucascodev/CommunityCenterTracker/releases).
3. Descompacte na pasta `Mods`, de forma que exista `Mods/CommunityCenterTracker/manifest.json`.
4. Abra o jogo pelo SMAPI.

## Como usar

Aperte `F6` dentro do jogo para abrir ou fechar a lista.

| Ação | Teclado / mouse | Controle |
| --- | --- | --- |
| Trocar de sala | Setas esquerda / direita | LB / RB |
| Rolar | Roda do mouse ou setas cima / baixo | — |
| Detalhes do item | Passe o mouse sobre o item | — |

## Configuração

O SMAPI cria o `config.json` na pasta do mod na primeira vez que o jogo roda com ele instalado.

| Opção | Padrão | Descrição |
| --- | --- | --- |
| `ToggleKey` | `F6` | Tecla que abre e fecha a lista. Aceita qualquer [keybind do SMAPI](https://stardewvalleywiki.com/Modding:Player_Guide/Key_Bindings), inclusive combinações como `LeftShift + F6`. |

## Traduções

Disponível em inglês e português. Para adicionar um idioma, copie [`i18n/default.json`](i18n/default.json) para `i18n/<locale>.json` (por exemplo `i18n/es.json`), traduza os valores e abra um pull request. Veja o [CONTRIBUTING.md](CONTRIBUTING.md).

## Build

Pré-requisitos: .NET SDK 6 ou superior, Stardew Valley 1.6 e SMAPI 4 instalados. O build referencia as DLLs do jogo, então não roda sem o jogo instalado.

```bash
git clone https://github.com/lucascodev/CommunityCenterTracker.git
cd CommunityCenterTracker
dotnet build
```

O pacote `Pathoschild.Stardew.ModBuildConfig` encontra a pasta do jogo e copia o mod para `Mods/` automaticamente. Se o jogo estiver em um caminho fora do padrão, defina `GamePath` no `.csproj`.

`dotnet build -c Release` também gera o zip de release em `bin/Release/net6.0/`.

### Estrutura

| Camada | Responsabilidade |
| --- | --- |
| `Domain` | Entidades `Bundle` e `BundleIngredient`, sem dependência do jogo |
| `Application` | Caso de uso `GetCommunityCenterProgress`, portas e DTOs |
| `Infrastructure` | Leitura do estado do jogo e parser de `Data/Bundles` |
| `Presentation` | ViewModels, menu, componentes de desenho (abas, cartões, slots) e configuração |

## Reportando bugs

Abra uma [issue](https://github.com/lucascodev/CommunityCenterTracker/issues) com o seu log do SMAPI. Envie o log em [smapi.io/log](https://smapi.io/log) e cole o link.

## Licença

[MIT](LICENSE)
