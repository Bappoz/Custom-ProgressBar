using System;
using System.Threading;
using System.Threading.Tasks;
using TerminalChomper;
using TerminalChomper.Core;
using TerminalChomper.ProgressBars;
using TerminalChomper.Spinners;
using TerminalChomper.TextEffects;
using TerminalChomper.UI;

class Program
{
    static async Task Main(string[] args)
    {
        // Inicializa suporte ANSI no Windows
        TerminalChomper.TerminalChomper.Initialize();
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Menu principal
        while (true)
        {
            Console.Clear();
            
            // Header com ASCII Art
            AsciiArt.BigText("DEMO", ConsoleColor.Cyan);
            Console.WriteLine();
            AsciiArt.Separator(50, '═', ConsoleColor.DarkGray, "TerminalChomper");
            Console.WriteLine();

            var menu = new Menu("🎨 Choose a demo to run:")
                .AddOption("🔳 Progress Bars")
                .AddOption("⏳ Spinners")
                .AddOption("✨ Text Effects")
                .AddOption("📦 Boxes & Tables")
                .AddOption("📝 Console Input")
                .AddOption("🎨 ANSI Colors")
                .AddOption("🚀 All Demos")
                .AddOption("❌ Exit");

            int choice = menu.Show();

            Console.WriteLine();

            switch (choice)
            {
                case 0: await DemoProgressBars(); break;
                case 1: await DemoSpinners(); break;
                case 2: await DemoTextEffects(); break;
                case 3: DemoBoxesAndTables(); break;
                case 4: DemoConsoleInput(); break;
                case 5: DemoAnsiColors(); break;
                case 6:
                    await DemoProgressBars();
                    await DemoSpinners();
                    await DemoTextEffects();
                    DemoBoxesAndTables();
                    DemoAnsiColors();
                    break;
                case 7:
                case -1:
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("👋 Goodbye!");
                    Console.ResetColor();
                    return;
            }

            Console.WriteLine();
            ConsoleInput.WaitForKey("Press any key to return to menu...", ConsoleColor.DarkGray);
        }
    }

    static async Task DemoProgressBars()
    {
        Console.Clear();
        AsciiArt.Separator(50, '─', ConsoleColor.Cyan, "Progress Bars");
        Console.WriteLine();

        // 1. Block Progress Bar
        Console.WriteLine("1️⃣  Block Progress Bar (Classic)");
        await RunProgressBar(new BlockProgressBar(width: 30, barColor: ConsoleColor.Green));

        // 2. Gradient Progress Bar
        Console.WriteLine("\n2️⃣  Gradient Progress Bar");
        await RunProgressBar(new GradientProgressBar(width: 35, barColor: ConsoleColor.Cyan));

        // 3. Wave Progress Bar
        Console.WriteLine("\n3️⃣  Wave Progress Bar (Animated)");
        await RunProgressBar(new WaveProgressBar(width: 30, barColor: ConsoleColor.Blue));

        // 4. Arrow Progress Bar
        Console.WriteLine("\n4️⃣  Arrow Progress Bar");
        await RunProgressBar(new ArrowProgressBar(width: 35, barColor: ConsoleColor.Yellow));

        // 5. Snake Progress Bar
        Console.WriteLine("\n5️⃣  Snake Progress Bar");
        await RunProgressBar(new SnakeProgressBar(width: 35, barColor: ConsoleColor.Magenta));

        // 6. Matrix Progress Bar
        Console.WriteLine("\n6️⃣  Matrix Progress Bar (Hacker Style)");
        await RunProgressBar(new MatrixProgressBar(width: 30, barColor: ConsoleColor.Green));

        // 7. Pulse/Heart Progress Bar
        Console.WriteLine("\n7️⃣  Pulse/Heart Progress Bar");
        await RunProgressBar(new PulseProgressBar(width: 30, barColor: ConsoleColor.Red));

        // 8. Vertical Block Progress Bar
        Console.WriteLine("\n8️⃣  Vertical Block Progress Bar (Wavy)");
        await RunProgressBar(new VerticalBlockProgressBar(width: 30, barColor: ConsoleColor.DarkCyan));

        // 9. Emoji Progress Bar
        Console.WriteLine("\n9️⃣  Emoji Progress Bar 🚀");
        await RunProgressBar(new EmojiProgressBar(width: 25));

        // 10. Circular Progress Bar
        Console.WriteLine("\n🔟 Circular Progress Bar");
        await RunProgressBar(new CircularProgressBar("Processing", barColor: ConsoleColor.Cyan));

        // 11. Original Eater (Pac-Man style)
        Console.WriteLine("\n🎮 Original Eater Progress Bar (Pac-Man Style)");
        await RunProgressBar(new EaterProgressBar(width: 30, barColor: ConsoleColor.Yellow));

        // 12. Multi Progress Bar
        Console.WriteLine("\n📊 Multi-Task Progress Bar");
        await DemoMultiProgressBar();

        // 13. Detailed Progress Bar
        Console.WriteLine("\n📈 Detailed Progress Bar (with stats)");
        await DemoDetailedProgressBar();
    }

    static async Task RunProgressBar(IProgressBar bar)
    {
        using var cts = new CancellationTokenSource();
        using var disposableBar = bar as IDisposable;

        var progress = bar.AsProgress();
        var runTask = bar.RunAsync(cts.Token);

        for (int p = 0; p <= 100; p += 2)
        {
            progress.Report(p);
            await Task.Delay(30);
        }

        await Task.Delay(200);
        cts.Cancel();
        
        try { await runTask; } catch { }
    }

    static async Task DemoMultiProgressBar()
    {
        using var multi = new MultiProgressBar(
            new[] { "Download", "Extract", "Install", "Configure" },
            width: 20,
            barColor: ConsoleColor.Cyan
        );

        var random = new Random();
        var progresses = new int[4];

        while (!multi.AllCompleted())
        {
            for (int i = 0; i < 4; i++)
            {
                if (progresses[i] < 100)
                {
                    progresses[i] = Math.Min(100, progresses[i] + random.Next(1, 8));
                    multi.UpdateProgress(i, progresses[i]);
                }
            }
            await Task.Delay(100);
        }

        await Task.Delay(500);
    }

    static async Task DemoDetailedProgressBar()
    {
        using var bar = new DetailedProgressBar(
            total: 100,
            width: 25,
            unit: "files",
            barColor: ConsoleColor.Cyan
        );

        using var cts = new CancellationTokenSource();
        var runTask = bar.RunAsync(cts.Token);

        for (int i = 0; i <= 100; i += 2)
        {
            bar.SetValue(i);
            await Task.Delay(50);
        }

        await Task.Delay(300);
        cts.Cancel();
        try { await runTask; } catch { }
    }

    static async Task DemoSpinners()
    {
        Console.Clear();
        AsciiArt.Separator(50, '─', ConsoleColor.Cyan, "Spinners");
        Console.WriteLine();

        var spinnerTypes = new[]
        {
            (SpinnerType.Classic, "Classic"),
            (SpinnerType.Dots, "Dots (Braille)"),
            (SpinnerType.Arrows, "Arrows"),
            (SpinnerType.Bounce, "Bounce"),
            (SpinnerType.Box, "Box"),
            (SpinnerType.Growing, "Growing Bars"),
            (SpinnerType.BouncingBall, "Bouncing Ball"),
            (SpinnerType.Moon, "Moon Phases 🌙"),
            (SpinnerType.Earth, "Earth 🌍"),
            (SpinnerType.Clock, "Clock 🕐"),
            (SpinnerType.Hearts, "Hearts 💕"),
            (SpinnerType.Weather, "Weather ☀️"),
            (SpinnerType.Nyan, "Nyan Cat 🐱"),
            (SpinnerType.Shark, "Shark 🦈"),
            (SpinnerType.Loading, "Loading Text")
        };

        foreach (var (type, name) in spinnerTypes)
        {
            using var spinner = new Spinner(type, name, frameDelayMs: 100);
            spinner.Start();
            await Task.Delay(1500);
            spinner.Stop($"{name} - Done!");
        }

        // Demo spinner with action
        Console.WriteLine("\n🔄 Spinner wrapping an async operation:");
        await TerminalChomper.TerminalChomper.WithSpinnerAsync(
            async () => await Task.Delay(2000),
            "Processing data",
            SpinnerType.Dots
        );
    }

    static async Task DemoTextEffects()
    {
        Console.Clear();
        AsciiArt.Separator(50, '─', ConsoleColor.Cyan, "Text Effects");
        Console.WriteLine();

        // Typewriter
        Console.WriteLine("⌨️  Typewriter Effect:");
        await TextEffects.TypewriterAsync("Hello, World! Welcome to TerminalChomper...", charDelayMs: 40, color: ConsoleColor.Green);

        await Task.Delay(500);

        // Rainbow
        Console.WriteLine("\n🌈 Rainbow Effect:");
        await TextEffects.RainbowAsync("This text cycles through rainbow colors!", cycleDelayMs: 150, cycles: 10);

        await Task.Delay(500);

        // Glitch
        Console.WriteLine("\n👾 Glitch/Matrix Effect:");
        await TextEffects.GlitchAsync("SYSTEM ACCESS GRANTED", iterations: 15, glitchDelayMs: 60);

        await Task.Delay(500);

        // Fade In
        Console.WriteLine("\n🔆 Fade In Effect:");
        await TextEffects.FadeInAsync("Fading into view...", charDelayMs: 50, color: ConsoleColor.Cyan);

        await Task.Delay(500);

        // Blink
        Console.WriteLine("\n💡 Blink Effect:");
        await TextEffects.BlinkAsync("ATTENTION!", blinkCount: 4, blinkDelayMs: 250, color: ConsoleColor.Yellow);

        await Task.Delay(500);

        // Banner
        Console.WriteLine("\n🏷️  Banner:");
        TextEffects.Banner("WELCOME TO THE APP", ConsoleColor.Magenta, ConsoleColor.White);

        await Task.Delay(500);

        // Countdown
        Console.WriteLine("\n⏱️  Countdown:");
        await TextEffects.CountdownAsync(3, "Starting in", ConsoleColor.Yellow);

        await Task.Delay(500);

        // Matrix Fall
        Console.WriteLine("\n🌧️  Matrix Fall Effect:");
        await TextEffects.MatrixFallAsync("MATRIX", fallDelayMs: 40, color: ConsoleColor.Green);
    }

    static void DemoBoxesAndTables()
    {
        Console.Clear();
        AsciiArt.Separator(50, '─', ConsoleColor.Cyan, "Boxes & Tables");
        Console.WriteLine();

        // Big Text
        Console.WriteLine("🔠 Big ASCII Text:");
        AsciiArt.BigText("HELLO!", ConsoleColor.Cyan);
        Console.WriteLine();

        // Different box styles
        Console.WriteLine("📦 Box Styles:\n");

        Boxes.DrawBox("Single Border Style", Boxes.BorderStyle.Single, ConsoleColor.White);
        Console.WriteLine();

        Boxes.DrawBox("Double Border Style", Boxes.BorderStyle.Double, ConsoleColor.Cyan);
        Console.WriteLine();

        Boxes.DrawBox("Rounded Border Style", Boxes.BorderStyle.Rounded, ConsoleColor.Yellow);
        Console.WriteLine();

        Boxes.DrawBox("Heavy Border Style", Boxes.BorderStyle.Heavy, ConsoleColor.Magenta);
        Console.WriteLine();

        // Box with title
        Console.WriteLine("📋 Box with Title:\n");
        Boxes.DrawBoxWithTitle(
            "Information",
            "This is a box with a title.\nIt can contain multiple lines.\nVery useful for displaying info!",
            Boxes.BorderStyle.Double,
            ConsoleColor.Cyan,
            ConsoleColor.Yellow,
            ConsoleColor.White
        );
        Console.WriteLine();

        // Table
        Console.WriteLine("📊 Table:\n");
        new Table()
        {
            BorderColor = ConsoleColor.DarkGray,
            HeaderColor = ConsoleColor.Cyan,
            RowColor = ConsoleColor.White,
            AlternateRowColor = ConsoleColor.Gray,
            BorderStyle = Boxes.BorderStyle.Single
        }
        .SetHeaders("Name", "Language", "Stars")
        .AddRow("TerminalChomper", "C#", "⭐⭐⭐⭐⭐")
        .AddRow("Spectre.Console", "C#", "⭐⭐⭐⭐")
        .AddRow("Rich", "Python", "⭐⭐⭐⭐")
        .AddRow("Chalk", "JavaScript", "⭐⭐⭐")
        .Draw();

        Console.WriteLine();

        // Status icons
        Console.WriteLine("ℹ️  Status Icons:\n");
        AsciiArt.Success("Operation completed successfully!");
        Console.WriteLine();
        AsciiArt.Warning("This is a warning message");
        Console.WriteLine();
        AsciiArt.Error("Something went wrong!");
        Console.WriteLine();
        AsciiArt.Info("Just an informational note");
    }

    static void DemoConsoleInput()
    {
        Console.Clear();
        AsciiArt.Separator(50, '─', ConsoleColor.Cyan, "Console Input");
        Console.WriteLine();

        // String input
        string name = ConsoleInput.AskString("What's your name?", "Guest");
        Console.WriteLine($"Hello, {name}!\n");

        // Number input
        int age = ConsoleInput.AskInt("How old are you?", 25, min: 1, max: 150);
        Console.WriteLine($"You are {age} years old.\n");

        // Confirmation
        bool likesCode = ConsoleInput.AskConfirm("Do you like coding?", true);
        Console.WriteLine(likesCode ? "Great! Me too! 🎉\n" : "That's okay! 😊\n");

        // Choice selection
        var languages = new[] { "C#", "Python", "JavaScript", "Go", "Rust" };
        string favorite = ConsoleInput.AskChoice("What's your favorite language?", languages);
        Console.WriteLine($"\n{favorite} is a great choice! 👍\n");

        // Password (opcional - comentado para não interromper demo)
        // string password = ConsoleInput.AskPassword("Enter a password");
        // Console.WriteLine($"Password length: {password.Length} characters\n");
    }

    static void DemoAnsiColors()
    {
        Console.Clear();
        AsciiArt.Separator(50, '─', ConsoleColor.Cyan, "ANSI Colors");
        Console.WriteLine();

        if (AnsiColors.IsSupported)
        {
            Console.WriteLine("✅ ANSI colors are supported!\n");

            // RGB Colors
            Console.WriteLine("🎨 RGB Colors:");
            Console.WriteLine($"{AnsiColors.Rgb(255, 0, 0)}Red{AnsiColors.ResetAll()} ");
            Console.WriteLine($"{AnsiColors.Rgb(0, 255, 0)}Green{AnsiColors.ResetAll()} ");
            Console.WriteLine($"{AnsiColors.Rgb(0, 0, 255)}Blue{AnsiColors.ResetAll()} ");
            Console.WriteLine($"{AnsiColors.Rgb(255, 165, 0)}Orange{AnsiColors.ResetAll()} ");
            Console.WriteLine($"{AnsiColors.Rgb(128, 0, 128)}Purple{AnsiColors.ResetAll()}");
            Console.WriteLine();

            // Text styles
            Console.WriteLine("✏️  Text Styles:");
            Console.WriteLine($"{AnsiColors.Bold}Bold Text{AnsiColors.ResetAll()}");
            Console.WriteLine($"{AnsiColors.Italic}Italic Text{AnsiColors.ResetAll()}");
            Console.WriteLine($"{AnsiColors.Underline}Underlined Text{AnsiColors.ResetAll()}");
            Console.WriteLine($"{AnsiColors.Strikethrough}Strikethrough Text{AnsiColors.ResetAll()}");
            Console.WriteLine($"{AnsiColors.Invert}Inverted Colors{AnsiColors.ResetAll()}");
            Console.WriteLine();

            // Gradient
            Console.WriteLine("🌈 Gradient Text:");
            AnsiColors.WriteLineGradient(
                "This is a beautiful gradient from red to blue!",
                (255, 0, 0),
                (0, 0, 255)
            );

            AnsiColors.WriteLineGradient(
                "And this one goes from cyan to magenta!",
                (0, 255, 255),
                (255, 0, 255)
            );

            AnsiColors.WriteLineGradient(
                "Green to Yellow gradient looks nice too!",
                (0, 255, 0),
                (255, 255, 0)
            );
        }
        else
        {
            Console.WriteLine("⚠️  ANSI colors are not fully supported in this terminal.");
            Console.WriteLine("Try running in Windows Terminal, VS Code terminal, or a modern terminal emulator.");
        }
    }
}
