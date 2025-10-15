# TerminalChomper

TerminalChomper é uma pequena biblioteca C# que desenha uma barra de progresso animada no terminal (estilo "muncher").

## Uso rápido

No seu projeto:
```csharp
var bar = new TerminalChomper.PacmanProgressBar(width:40);
bar.Report(10);
await bar.RunAsync();
