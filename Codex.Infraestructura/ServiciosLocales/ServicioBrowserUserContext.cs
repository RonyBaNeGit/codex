namespace CPM.Codex.Infraestructura.ServiciosLocales
{
    using CPM.Codex.Aplicacion.Contratos;
    using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 19/12/2025 12:53:17.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class ServicioBrowserUserContext : IServicioUserContext
    {
        /// <summary>
        /// wefewf.
        /// </summary>
        private const string Key = "codex:user-id";

        /// <summary>
        /// sdfdsf.
        /// </summary>
        private readonly ProtectedLocalStorage storage;

        /// <summary>
        /// sdfdf.
        /// </summary>
        private readonly SemaphoreSlim gate = new(1, 1);

        /// <summary>
        /// dddd.
        /// </summary>
        /// <param name="storage">fgh.</param>
        public ServicioBrowserUserContext(ProtectedLocalStorage storage) => this.storage = storage;

        /// <summary>
        /// dff.
        /// </summary>
        /// <returns>fgg.</returns>
        public async Task<string> GetOrCreateUserKeyAsync()
        {
            await gate.WaitAsync();
            try
            {
                var result = await storage.GetAsync<string>(Key);
                if (result.Success && !string.IsNullOrWhiteSpace(result.Value))
                {
                    return Sanitize(result.Value);
                }

                var newId = Guid.NewGuid().ToString("N");
                await storage.SetAsync(Key, newId);
                return newId;
            }
            finally
            {
                gate.Release();
            }
        }

        /// <summary>
        /// /dsfdfdf.
        /// </summary>
        /// <param name="input">dfgg.</param>
        /// <returns>dfgfg.</returns>
        private static string Sanitize(string input)
        {
            // Debe ser seguro como nombre de carpeta/archivo.
            foreach (var c in System.IO.Path.GetInvalidFileNameChars())
            {
                input = input.Replace(c, '_');
            }

            return input.Trim();
        }
    }
}
