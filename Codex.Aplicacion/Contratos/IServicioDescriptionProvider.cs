namespace CPM.Codex.Aplicacion.Contratos
{
    using CPM.Codex.Dominio.Modelos;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 17:07:52.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public interface IServicioDescriptionProvider
    {
        /// <summary>
        /// asdsd.
        /// </summary>
        /// <param name="classes">www.</param>
        /// <param name="useAi">ghjhj.</param>
        /// <returns>ghjjhj.</returns>
        Task PopulateDescriptionsAsync(List<ClassDef> classes, bool useAi);
    }
}