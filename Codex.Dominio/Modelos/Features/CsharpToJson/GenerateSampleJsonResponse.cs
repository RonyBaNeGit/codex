namespace CPM.Codex.Dominio.Modelos.Features.CsharpToJson
{
    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 12:32:09.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed record GenerateSampleJsonResponse(
         bool Success,
         string? Json,
         string? Error
     )
    {
        /// <summary>
        /// sfsdfds.
        /// </summary>
        /// <param name="json">regrg.</param>
        /// <returns>wefewf.</returns>
        public static GenerateSampleJsonResponse Ok(string json) => new(true, json, null);

        /// <summary>
        /// wefewfe.
        /// </summary>
        /// <param name="error">wefewf.</param>
        /// <returns>wefwef.</returns>
        public static GenerateSampleJsonResponse Fail(string error) => new(false, null, error);
    }
}