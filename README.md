# Alchemy Memory Card

Jogo da memória em **C# + WPF** com tema alquímico, interface desktop, sistema de pontuação progressiva e ranking persistente (Top 10).

## Visão Geral

O projeto apresenta uma experiência clássica de jogo da memória com:

- 20 cartas (10 pares) embaralhadas a cada partida.
- Fase inicial de memorização (3 segundos) com todas as cartas viradas.
- Sistema de pontuação com bônus por sequência de acertos.
- Cronômetro em tempo real.
- Ranking local persistente em arquivo `ranking.json`.

## Funcionalidades

- **Menu inicial** com entrada de nome do jogador (até 20 caracteres).
- **Tabuleiro 5x4** com animações de virar carta e fade-out ao acertar pares.
- **HUD de partida** com:
  - pontuação atual;
  - bônus atual;
  - tempo decorrido.
- **Tela de ranking** com os 10 melhores jogadores.
- **Persistência local** de resultados entre execuções.

## Regras do Jogo e Pontuação

1. O jogador informa o nome e inicia a partida.
2. Todas as cartas ficam abertas por 3 segundos para memorização.
3. Após esse tempo, as cartas são fechadas e o cronômetro começa.
4. A cada jogada, o jogador revela 2 cartas:
   - **Se acertar o par**:
     - marca as cartas como concluídas;
     - ganha `20 + bônus atual` pontos;
     - o bônus aumenta em `+10` para o próximo acerto consecutivo.
   - **Se errar o par**:
     - perde `5` pontos;
     - o bônus volta para `0`.
5. Ao encontrar os 10 pares:
   - o tempo é finalizado;
   - a pontuação é salva no ranking;
   - a tela de ranking é exibida.

### Critério de Ordenação do Ranking

O Top 10 é ordenado por:

1. maior pontuação;
2. menor tempo;
3. data/hora mais antiga (desempate final).

## Tecnologias Utilizadas

- **.NET** (`net10.0-windows`)
- **WPF** (Windows Presentation Foundation)
- **SharpVectors.Wpf** (renderização do logo SVG)
- **System.Text.Json** (persistência do ranking)

## Requisitos

- Windows 10/11
- SDK do .NET compatível com `net10.0-windows`

> Se sua máquina ainda não tiver suporte ao .NET 10, ajuste temporariamente o `TargetFramework` no arquivo `MemoryGame.csproj` para uma versão instalada (ex.: `net8.0-windows`) para desenvolvimento local.

## Como Executar Localmente

No terminal, na raiz do projeto:

```bash
dotnet restore
dotnet build
dotnet run
```

## Gerar Build de Distribuição

Exemplo de publicação para Windows x64:

```bash
dotnet publish -c Release -r win-x64 --self-contained false -o GameBuild
```

Os arquivos compilados serão gerados em `GameBuild`.

## Estrutura do Projeto

```text
Alchemy-Memory-Card/
├── assets/                 # imagens das cartas, fundo e logo
├── App.xaml                # configuração da aplicação WPF
├── MainWindow.xaml         # layout das telas (menu, jogo, ranking)
├── MainWindow.xaml.cs      # lógica principal do jogo e animações
├── LeaderboardManager.cs   # persistência e ordenação do ranking
├── MemoryGame.csproj       # configuração do projeto
└── ranking.json            # criado automaticamente após partidas
```

## Assets Esperados

Para funcionamento completo, a pasta `assets` deve conter:

- `background.png`
- `logo.svg`
- `Memory.jpg` (verso da carta)
- `memory_1.jpg` até `memory_10.jpg` (faces das cartas)

## Persistência de Dados

O ranking é salvo no arquivo `ranking.json` no diretório de execução da aplicação.  
Se o arquivo não existir, ele será criado automaticamente ao finalizar uma partida.

## Melhorias Futuras (Sugestões)

- Níveis de dificuldade (diferentes tamanhos de tabuleiro)
- Efeitos sonoros e trilha
- Suporte a tema claro/escuro
- Exportação/importação do ranking
- Modo multiplayer local por turnos

## Licença

Defina aqui a licença do projeto (ex.: MIT) conforme sua preferência.
