// Re-exports all namespaces for easy importing
// Just add: using TerminalChomper;

// Core exports
global using TerminalChomper.Core;

// Progress Bars
global using TerminalChomper.ProgressBars;

// Spinners
global using TerminalChomper.Spinners;

// Text Effects
global using TerminalChomper.TextEffects;

// UI Components
global using TerminalChomper.UI;

namespace TerminalChomper
{
    /// <summary>
    /// TerminalChomper - A fun and modular terminal customization library
    /// 
    /// Features:
    /// - Multiple animated progress bar styles
    /// - Customizable spinners
    /// - Text effects (typewriter, rainbow, glitch, etc.)
    /// - ASCII Art and big text
    /// - Tables, Boxes, and Menus
    /// - ANSI color support
    /// - Input helpers
    /// 
    /// Quick Start:
    /// <code>
    /// using TerminalChomper;
    /// 
    /// // Progress Bar
    /// using var bar = new BlockProgressBar();
    /// var progress = bar.AsProgress();
    /// var runTask = bar.RunAsync();
    /// progress.Report(50);
    /// 
    /// // Spinner
    /// using var spinner = new Spinner(SpinnerType.Dots, "Loading...");
    /// spinner.Start();
    /// // ... do work ...
    /// spinner.Stop("Done!");
    /// 
    /// // Text Effects
    /// await TextEffects.TypewriterAsync("Hello World!");
    /// await TextEffects.RainbowAsync("Rainbow Text!");
    /// 
    /// // UI
    /// Boxes.DrawBox("Hello", Boxes.BorderStyle.Double);
    /// new Table()
    ///     .SetHeaders("Name", "Age")
    ///     .AddRow("John", "25")
    ///     .Draw();
    /// </code>
    /// </summary>
    public static class TerminalChomper
    {
        /// <summary>
        /// Library version
        /// </summary>
        public const string Version = "1.0.0";

        /// <summary>
        /// Initializes the library and enables ANSI support on Windows
        /// </summary>
        public static void Initialize()
        {
            AnsiColors.EnableWindowsAnsi();
        }

        /// <summary>
        /// Quick helper to show a spinner while running an async task
        /// </summary>
        public static async Task<T> WithSpinnerAsync<T>(
            Func<Task<T>> action,
            string message = "Loading",
            SpinnerType spinnerType = SpinnerType.Dots)
        {
            using var spinner = new Spinner(spinnerType, message);
            return await spinner.RunAsync(action);
        }

        /// <summary>
        /// Quick helper to show a spinner while running an async task
        /// </summary>
        public static async Task WithSpinnerAsync(
            Func<Task> action,
            string message = "Loading",
            SpinnerType spinnerType = SpinnerType.Dots)
        {
            using var spinner = new Spinner(spinnerType, message);
            await spinner.RunAsync(action);
        }
    }
}
