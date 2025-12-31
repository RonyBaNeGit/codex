namespace CPM.Codex.Dominio.Modelos
{
    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 16/10/2025 10:16:47.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public class ClassDef
    {
        /// <summary>
        /// sdsd.
        /// </summary>
        public string ClassName { get; set; } = string.Empty;

        /// <summary>
        /// fdsdfdf.
        /// </summary>
        public string? ClassSummary { get; set; }

        /// <summary>
        /// sdfdsf.
        /// </summary>
        public List<PropertyDef> Properties { get; set; } = new();
    }
}