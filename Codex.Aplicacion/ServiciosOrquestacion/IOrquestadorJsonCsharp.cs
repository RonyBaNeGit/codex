namespace CPM.Codex.Aplicacion.ServiciosOrquestacion
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using CPM.Codex.Dominio.Modelos.Features.JsonToCsharp;

    /// <summary>
    /// asdsd.
    /// </summary>
    public interface IOrquestadorJsonCsharp
    {
        /// <summary>
        /// sdasd.
        /// </summary>
        /// <param name="request">asdd.</param>
        /// <returns>asdsd.</returns>
        Task<GenerarClasesDesdeJsonResponse> GenerarClasesAsync(GenerarClasesDesdeJsonRequest request);
    }
}
