namespace CPM.Codex.Dominio.Features.CsharpToJson
{
    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 12:30:11.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed record GenerateSampleJsonRequest(
           string CsharpCode,
           string? RootClassName,
           bool Pretty
       );
}