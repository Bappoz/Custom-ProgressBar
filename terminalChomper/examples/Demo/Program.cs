using System;
using System.Threading;
using System.Threading.Tasks;
using TerminalChomper; // note: namespace is 'TerminalChomper' with capital T

class Program
{
    static async Task Main(string[] args)
    {
        using var cts = new CancellationTokenSource();

        // Create the progress bar (width 30)
        using var bar = new EaterProgressBar(width: 30);

        // Get an IProgress<int> that forwards to the bar.Report
        var progress = bar.AsProgress();

        // Start the animation in background
        var runTask = bar.RunAsync(cts.Token);

        // Simulate work that reports progress
        for (int p = 0; p <= 100; p++)
        {
            progress.Report(p);
            await Task.Delay(40);
        }

        // Wait a bit so final frame renders, then cancel the animation loop
        await Task.Delay(300);
        cts.Cancel();

        // Ensure the RunAsync finishes
        await runTask;
    }
}