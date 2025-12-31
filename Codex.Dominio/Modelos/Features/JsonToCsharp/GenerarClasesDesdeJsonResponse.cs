namespace CPM.Codex.Dominio.Modelos.Features.JsonToCsharp
{
    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 18/12/2025 16:20:09.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>

    public sealed record GenerarClasesDesdeJsonResponse(
            bool Success,
            string? Code,
            string? Error
        )
    {
        /// <summary>
        /// fdfgdfg.
        /// </summary>
        /// <param name="code">rhrh.</param>
        /// <returns>ewfef.</returns>
        public static GenerarClasesDesdeJsonResponse Ok(string code) => new(true, code, null);

        /// <summary>
        /// fdfgdfg.
        /// </summary>
        /// <param name="error">rhrh.</param>
        /// <returns>ewfef.</returns>
        public static GenerarClasesDesdeJsonResponse Fail(string error) => new(false, null, error);
    }
}