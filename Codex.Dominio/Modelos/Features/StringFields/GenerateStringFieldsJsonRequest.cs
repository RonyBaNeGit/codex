namespace CPM.Codex.Dominio.Modelos.Features.StringFields
{
    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 15:56:40.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed record GenerateStringFieldsJsonRequest(
        string RawFields,
        bool Pretty = true
    );
}