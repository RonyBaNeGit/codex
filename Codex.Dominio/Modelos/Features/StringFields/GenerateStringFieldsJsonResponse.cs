namespace CPM.Codex.Dominio.Modelos.Features.StringFields
{
    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 15:57:27.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed record GenerateStringFieldsJsonResponse(
               bool Success,
               string? Json,
               string? Error
           )
    {
        /// <summary>
        /// dfsdf.
        /// </summary>
        /// <param name="json">gdfgf.</param>
        /// <returns>fghg.</returns>
        public static GenerateStringFieldsJsonResponse Ok(string json) =>
            new(true, json, null);

        /// <summary>
        /// sfdsf.
        /// </summary>
        /// <param name="error">rr.</param>
        /// <returns>dfg.</returns>
        public static GenerateStringFieldsJsonResponse Fail(string error) =>
            new(false, null, error);
    }
}