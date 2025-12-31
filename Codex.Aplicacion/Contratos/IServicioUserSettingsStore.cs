namespace CPM.Codex.Aplicacion.Contratos
{
    using CPM.Codex.Dominio.Modelos.Sealed;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 17:01:23.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public interface IServicioUserSettingsStore
    {
        /// <summary>
        /// dfdsf.
        /// </summary>
        /// <returns>dfgfg.</returns>
        Task<UserSettings> LoadAsync();

        /// <summary>
        /// sdfdf.
        /// </summary>
        /// <param name="settings">dfgfg.</param>
        /// <returns>dfgg.</returns>
        Task SaveAsync(UserSettings settings);
    }
}