namespace CPM.Codex.Dominio.Modelos.Features.JsonToCsharp
{
    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 18/12/2025 16:19:26.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed record GenerarClasesDesdeJsonRequest(
           string Json,
           string Namespace,
           string ClassName,
           string AuthorName,
           string AuthorId,
           bool UseAiDescriptions
       );
}
