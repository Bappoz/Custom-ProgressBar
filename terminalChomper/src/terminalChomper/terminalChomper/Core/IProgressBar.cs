using System;
using System.Threading;
using System.Threading.Tasks;

namespace TerminalChomper.Core
{
    /// <summary>
    /// Interface base para todas as barras de progresso
    /// </summary>
    public interface IProgressBar : IDisposable
    {
        /// <summary>
        /// Reporta o progresso atual (0-100)
        /// </summary>
        void Report(int percent);

        /// <summary>
        /// Retorna um IProgress<int> para integração com APIs .NET
        /// </summary>
        IProgress<int> AsProgress();

        /// <summary>
        /// Inicia a animação da barra de progresso
        /// </summary>
        Task RunAsync(CancellationToken cancellationToken = default);
    }
}
