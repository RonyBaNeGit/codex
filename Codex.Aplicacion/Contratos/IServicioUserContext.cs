namespace CPM.Codex.Aplicacion.Contratos
{
    /// <summary>
    /// Provee un identificador estable por "usuario" (perfil de navegador) para escenarios sin autenticación.
    /// </summary>
    public interface IServicioUserContext
    {
        /// <summary>
        /// Obtiene el identificador del usuario (GUID) persistido en el navegador.
        /// Si no existe, lo crea y lo guarda.
        /// </summary>
        /// <returns>> representing the asynchronous operation.</returns>
        Task<string> GetOrCreateUserKeyAsync();
    }
}