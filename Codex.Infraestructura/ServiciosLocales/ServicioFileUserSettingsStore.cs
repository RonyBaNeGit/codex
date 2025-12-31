namespace CPM.Codex.Infraestructura.ServiciosLocales
{
    using System.Text.Json;
    using CPM.Codex.Aplicacion.Contratos;
    using CPM.Codex.Dominio.Modelos.Sealed;
    using Microsoft.AspNetCore.DataProtection;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 19/12/2025 12:57:13.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class ServicioFileUserSettingsStore : IServicioUserSettingsStore
    {
        /// <summary>
        /// dsfdf.
        /// </summary>
        private readonly IServicioUserContext userContext;

        /// <summary>
        /// dsfdf.
        /// </summary>
        private readonly IDataProtector protector;

        /// <summary>
        /// sdff.
        /// </summary>
        private readonly SemaphoreSlim gate = new(1, 1);

        /// <summary>
        /// sdfdf.
        /// </summary>
        private readonly string rootPath;

        /// <summary>
        /// sdfdf.
        /// </summary>
        /// <param name="userContext">dff.</param>
        /// <param name="dp">effef.</param>
        public ServicioFileUserSettingsStore(IServicioUserContext userContext, IDataProtectionProvider dp)
        {
            this.userContext = userContext;
            protector = dp.CreateProtector("codex:user-settings:v1");
            rootPath = Path.Combine(AppContext.BaseDirectory, "App_Data", "Codex");
        }

        /// <summary>
        /// dsfdff.
        /// </summary>
        /// <returns>dsff.</returns>
        public async Task<UserSettings> LoadAsync()
        {
            var file = await GetSettingsFilePathAsync();

            if (!File.Exists(file))
            {
                return new UserSettings();
            }

            await gate.WaitAsync();
            try
            {
                var protectedText = await File.ReadAllTextAsync(file);
                var json = protector.Unprotect(protectedText);
                return JsonSerializer.Deserialize<UserSettings>(json) ?? new UserSettings();
            }
            catch
            {
                return new UserSettings();
            }
            finally
            {
                gate.Release();
            }
        }

        /// <summary>
        /// dddd.
        /// </summary>
        /// <param name="settings">ggfg.</param>
        /// <returns>fgfg.</returns>
        public async Task SaveAsync(UserSettings settings)
        {
            var file = await GetSettingsFilePathAsync();
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);

            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            var protectedText = protector.Protect(json);

            await gate.WaitAsync();
            try
            {
                var tmp = file + ".tmp";
                await File.WriteAllTextAsync(tmp, protectedText);
                File.Copy(tmp, file, overwrite: true);
                File.Delete(tmp);
            }
            finally
            {
                gate.Release();
            }
        }

        /// <summary>
        /// lkk.
        /// </summary>
        /// <returns>hjhj.</returns>
        private async Task<string> GetSettingsFilePathAsync()
        {
            var userKey = await userContext.GetOrCreateUserKeyAsync();
            return Path.Combine(rootPath, "users", userKey, "settings.protected");
        }
    }
}
