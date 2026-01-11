# 🎨 TerminalChomper

**TerminalChomper** é uma biblioteca C# divertida e modular para customização de terminal com barras de progresso animadas, spinners, efeitos de texto, ASCII art, tabelas, menus e muito mais!

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

## ✨ Features

- 🔳 **13+ Barras de Progresso** - Block, Gradient, Wave, Arrow, Snake, Matrix, Pulse, Emoji, Retro, Circular, Multi-task e mais!
- ⏳ **15+ Spinners Animados** - Dots, Arrows, Moon, Earth, Hearts, Clock, Nyan Cat, Shark e mais!
- ✨ **Efeitos de Texto** - Typewriter, Rainbow, Glitch, Fade In, Blink, Matrix Fall
- 📦 **Componentes UI** - Boxes, Tables, Menus interativos, Status Bar
- 🎨 **Cores ANSI/RGB** - Suporte completo a cores RGB e estilos de texto
- 📝 **Input Helpers** - Prompts coloridos com validação

## 🚀 Instalação

### Via NuGet (quando publicado)

```bash
dotnet add package TerminalChomper
```

### Via referência de projeto

```bash
dotnet add reference path/to/terminalChomper.csproj
```

## 📖 Uso Rápido

```csharp
using TerminalChomper;
using TerminalChomper.ProgressBars;
using TerminalChomper.Spinners;
using TerminalChomper.TextEffects;
using TerminalChomper.UI;

// Inicializa (habilita cores ANSI no Windows)
TerminalChomper.TerminalChomper.Initialize();
```

### 🔳 Barras de Progresso

```csharp
// Barra clássica com blocos
using var bar = new BlockProgressBar(width: 30, barColor: ConsoleColor.Green);
var progress = bar.AsProgress();
var runTask = bar.RunAsync();

for (int i = 0; i <= 100; i++)
{
    progress.Report(i);
    await Task.Delay(50);
}
await runTask;
```

**Tipos de barras disponíveis:**

| Classe                     | Descrição                | Exemplo                   |
| -------------------------- | ------------------------ | ------------------------- | ---------- | ------- |
| `BlockProgressBar`         | Blocos sólidos clássicos | `[████████░░░░░░░] 55%`   |
| `GradientProgressBar`      | Gradiente de caracteres  | `[████▓▓▒▒░░░░░░░] 55%`   |
| `WaveProgressBar`          | Onda animada             | `[≋≋≋≋≋≈≈≈~~~~] 55%`      |
| `ArrowProgressBar`         | Setas animadas           | `[>>>>>>>>------] 55%`    |
| `SnakeProgressBar`         | Cobra deslizando         | `[═══════●═══════] 55%`   |
| `MatrixProgressBar`        | Estilo Matrix/Hacker     | `[01001101010101] 55%`    |
| `PulseProgressBar`         | Corações pulsando        | `[♥‿♥‿♥‿♥‿♥‿♥    ] 55%`   |
| `VerticalBlockProgressBar` | Blocos verticais         | `[▁▃▄▅▆▇█████▁▁▁] 55%`    |
| `EmojiProgressBar`         | Com emojis               | `🚀▓▓▓▓▓▓▓░░░░░🌟 55%`    |
| `RetroProgressBar`         | Estilo retro com borda   | Box estilizado            |
| `CircularProgressBar`      | Círculo preenchendo      | `◐ 55% Loading...`        |
| `EaterProgressBar`         | Pac-Man style            | `▒▒▒▒▒▒ᗧ•••••••• 55%`     |
| `DetailedProgressBar`      | Com estatísticas         | `[████░░░░] 55%           | ETA: 00:02 | 55/100` |
| `MultiProgressBar`         | Múltiplas tarefas        | Várias barras simultâneas |

### ⏳ Spinners

```csharp
// Spinner simples
using var spinner = new Spinner(SpinnerType.Dots, "Loading...");
spinner.Start();
await Task.Delay(3000);
spinner.Stop("Done!");

// Spinner envolvendo uma tarefa
var result = await TerminalChomper.TerminalChomper.WithSpinnerAsync(
    async () => {
        await Task.Delay(2000);
        return 42;
    },
    "Processing...",
    SpinnerType.Moon
);
```

**Tipos de spinners:**
`Classic` | `Dots` | `Arrows` | `Clock` | `Moon` | `Earth` | `Hearts` | `Bounce` | `Box` | `BouncingBall` | `Growing` | `Shark` | `Weather` | `Nyan` | `Loading`

### ✨ Efeitos de Texto

```csharp
// Efeito máquina de escrever
await TextEffects.TypewriterAsync("Hello, World!", charDelayMs: 50, color: ConsoleColor.Green);

// Texto rainbow animado
await TextEffects.RainbowAsync("Rainbow Text!", cycleDelayMs: 100, cycles: 10);

// Efeito glitch/matrix
await TextEffects.GlitchAsync("SYSTEM ACCESS GRANTED", iterations: 15);

// Texto com fade in
await TextEffects.FadeInAsync("Fading in...", charDelayMs: 30);

// Texto piscando
await TextEffects.BlinkAsync("WARNING!", blinkCount: 5);

// Banner estilizado
TextEffects.Banner("WELCOME", ConsoleColor.Cyan, ConsoleColor.White);

// Contagem regressiva
await TextEffects.CountdownAsync(3, "Starting in");

// Efeito Matrix (texto caindo)
await TextEffects.MatrixFallAsync("MATRIX", fallDelayMs: 50);
```

### 📦 Boxes & Tables

```csharp
// Caixa simples
Boxes.DrawBox("Hello World!", Boxes.BorderStyle.Double, ConsoleColor.Cyan);

// Caixa com título
Boxes.DrawBoxWithTitle("Info", "This is the content.\nWith multiple lines!",
    Boxes.BorderStyle.Rounded);

// Tabela
new Table()
    .SetHeaders("Name", "Age", "City")
    .AddRow("Alice", "25", "NYC")
    .AddRow("Bob", "30", "LA")
    .AddRow("Charlie", "35", "Chicago")
    .Draw();
```

**Estilos de borda:** `Single` | `Double` | `Rounded` | `Heavy` | `Ascii`

### 🔠 ASCII Art

```csharp
// Texto grande
AsciiArt.BigText("HELLO", ConsoleColor.Cyan);

// Separadores
AsciiArt.Separator(50, '═', ConsoleColor.Gray, "Section Title");

// Ícones de status
AsciiArt.Success("Operation completed!");
AsciiArt.Warning("Be careful!");
AsciiArt.Error("Something failed!");
AsciiArt.Info("Just FYI...");
```

### 📝 Console Input

```csharp
// String com valor padrão
string name = ConsoleInput.AskString("Your name?", "Guest");

// Número com validação
int age = ConsoleInput.AskInt("Your age?", defaultValue: 25, min: 1, max: 150);

// Confirmação sim/não
bool confirm = ConsoleInput.AskConfirm("Continue?", defaultValue: true);

// Seleção de lista
string choice = ConsoleInput.AskChoice("Pick one:", new[] { "Option A", "Option B", "Option C" });

// Senha (texto oculto)
string password = ConsoleInput.AskPassword("Password:");

// Esperar tecla
ConsoleInput.WaitForKey("Press any key...");
```

### 🎨 Menu Interativo

```csharp
var menu = new Menu("Choose an option:")
    .AddOption("Start Game", () => StartGame())
    .AddOption("Settings", () => ShowSettings())
    .AddOption("Exit");

int selected = menu.Show();
```

### 🌈 Cores ANSI/RGB

```csharp
// Verificar suporte
if (AnsiColors.IsSupported)
{
    // Cores RGB
    Console.WriteLine($"{AnsiColors.Rgb(255, 128, 0)}Orange text{AnsiColors.ResetAll()}");

    // Estilos
    Console.WriteLine($"{AnsiColors.Bold}Bold{AnsiColors.ResetAll()}");
    Console.WriteLine($"{AnsiColors.Italic}Italic{AnsiColors.ResetAll()}");
    Console.WriteLine($"{AnsiColors.Underline}Underlined{AnsiColors.ResetAll()}");

    // Gradiente
    AnsiColors.WriteLineGradient("Beautiful gradient!", (255, 0, 0), (0, 0, 255));
}
```

## 🏃 Executar o Demo

```bash
cd terminalChomper/examples/Demo
dotnet run
```

## 📁 Estrutura do Projeto

```
terminalChomper/
├── src/terminalChomper/terminalChomper/
│   ├── Core/                    # Classes base e interfaces
│   │   ├── ConsoleHelper.cs
│   │   ├── IProgressBar.cs
│   │   └── ProgressBarBase.cs
│   ├── ProgressBars/           # Todas as barras de progresso
│   │   ├── BlockProgressBar.cs
│   │   ├── GradientProgressBar.cs
│   │   ├── WaveProgressBar.cs
│   │   └── ... (13+ tipos)
│   ├── Spinners/               # Spinners animados
│   │   └── Spinner.cs
│   ├── TextEffects/            # Efeitos de texto
│   │   └── TextEffects.cs
│   ├── UI/                     # Componentes de UI
│   │   ├── AsciiArt.cs
│   │   ├── Boxes.cs
│   │   ├── ConsoleInput.cs
│   │   ├── Menu.cs
│   │   ├── StatusBar.cs
│   │   └── Table.cs
│   ├── AnsiColors.cs           # Suporte a cores ANSI/RGB
│   └── terminalChomper.cs      # Classe original (Pac-Man)
├── examples/Demo/              # Aplicação de demonstração
└── README.md
```

## 🤝 Contribuindo

Contribuições são bem-vindas! Sinta-se à vontade para:

1. Criar novas barras de progresso
2. Adicionar novos spinners
3. Implementar novos efeitos de texto
4. Melhorar a documentação

## 📄 Licença

MIT License - veja [LICENSE](LICENSE) para detalhes.

---

Feito com 💜 e muitos caracteres Unicode ✨
