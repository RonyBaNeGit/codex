namespace CPM.Codex.Aplicacion.Contratos
{
    using CPM.Codex.Dominio.Modelos.Sealed;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 17:03:08.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public interface IServicioGlossaryStore
    {
        /// <summary>
        /// asdsd.
        /// </summary>
        /// <returns>www.</returns>
        Task<DescriptionGlossaryData> LoadAsync();

        /// <summary>
        /// wwwvv.
        /// </summary>
        /// <param name="data">sdf.</param>
        /// <returns>ffff.</returns>
        Task SaveAsync(DescriptionGlossaryData data);
    }
}