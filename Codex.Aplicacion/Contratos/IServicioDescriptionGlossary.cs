namespace CPM.Codex.Aplicacion.Contratos
{
    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 17:04:52.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public interface IServicioDescriptionGlossary
    {
        /// <summary>
        /// asdasdsd.
        /// </summary>
        /// <param name="className">ddsfdf.</param>
        /// <returns>dfgfgg.</returns>
        Task<string?> GetClassDescriptionAsync(string className);

        /// <summary>
        /// fsdfdf.
        /// </summary>
        /// <param name="className">ffff.</param>
        /// <param name="description">rgrgrg.</param>
        /// <returns>eerr.</returns>
        Task AddOrUpdateClassDescriptionAsync(string className, string description);

        /// <summary>
        /// wdwdwd.
        /// </summary>
        /// <param name="className">sfdf.</param>
        /// <param name="propertyName">sff.</param>
        /// <returns>eeff.</returns>
        Task<string?> GetPropertyDescriptionAsync(string className, string propertyName);

        /// <summary>
        /// wbbb.
        /// </summary>
        /// <param name="className">eeff.</param>
        /// <param name="propertyName">rgrg.</param>
        /// <param name="description">rggg.</param>
        /// <returns>rthth.</returns>
        Task AddOrUpdatePropertyDescriptionAsync(string className, string propertyName, string description);

        /// <summary>
        /// wffwf.
        /// </summary>
        /// <returns>efefef.</returns>
        Task<IReadOnlyList<KeyValuePair<string, string>>> GetGenericPropertyEntriesAsync();

        /// <summary>
        /// fdsf.
        /// </summary>
        /// <param name="entries">dddd.</param>
        /// <returns>fdgg.</returns>
        Task ReplaceGenericPropertyEntriesAsync(IEnumerable<(string PropertyName, string Description)> entries);

        /// <summary>
        /// wffwf.
        /// </summary>
        /// <returns>efefef.</returns>
        Task<IReadOnlyList<KeyValuePair<string, string>>> GetClassEntriesAsync();

        /// <summary>
        /// fdsf.
        /// </summary>
        /// <param name="entries">dddd.</param>
        /// <returns>fdgg.</returns>
        Task ReplaceClassEntriesAsync(IEnumerable<(string ClassName, string Description)> entries);
    }
}