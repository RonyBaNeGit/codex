namespace CPM.Codex.Infraestructura.Glosario
{
    using System.Text.Json;
    using CPM.Codex.Aplicacion.Contratos;
    using CPM.Codex.Dominio.Modelos.Sealed;
    using Microsoft.Extensions.Hosting;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 19/12/2025 13:15:23.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class ServicioSharedGlossaryStore : IServicioGlossaryStore
        {
        /// <summary>
        /// gfhgfh.
        /// </summary>
            private static readonly JsonSerializerOptions JsonOptions = new()
            {
                WriteIndented = true,
            };

        /// <summary>
        /// rthtrh.
        /// </summary>
            private readonly SemaphoreSlim gate = new(1, 1);

        /// <summary>
        /// rthth.
        /// </summary>
            private readonly string filePath;

        /// <summary>
        /// rthth.
        /// </summary>
        /// <param name="env">tyjtjyj.</param>
            public ServicioSharedGlossaryStore(IHostEnvironment env)
            {
                var dir = Path.Combine(env.ContentRootPath, "App_Data");
                Directory.CreateDirectory(dir);
                filePath = Path.Combine(dir, "codex-glossary.json");
            }

        /// <summary>
        /// fdgdfgf.
        /// </summary>
        /// <returns>ggg.</returns>
            public async Task<DescriptionGlossaryData> LoadAsync()
            {
                await gate.WaitAsync();
                try
                {
                    if (!File.Exists(filePath))
                    {
                        return new DescriptionGlossaryData();
                    }

                    var json = await File.ReadAllTextAsync(filePath);
                    if (string.IsNullOrWhiteSpace(json))
                    {
                        return new DescriptionGlossaryData();
                    }

                    return JsonSerializer.Deserialize<DescriptionGlossaryData>(json, JsonOptions)
                           ?? new DescriptionGlossaryData();
                }
                catch
                {
                    // JSON inválido: no romper la app
                    return new DescriptionGlossaryData();
                }
                finally
                {
                    gate.Release();
                }
            }

        /// <summary>
        /// ergergr.
        /// </summary>
        /// <param name="data">thh.</param>
        /// <returns>thth.</returns>
            public async Task SaveAsync(DescriptionGlossaryData data)
            {
                data ??= new DescriptionGlossaryData();

                var json = JsonSerializer.Serialize(data, JsonOptions);

                await gate.WaitAsync();
                try
                {
                    var tmp = filePath + ".tmp";
                    await File.WriteAllTextAsync(tmp, json);
                    File.Copy(tmp, filePath, overwrite: true);
                    File.Delete(tmp);
                }
                finally
                {
                    gate.Release();
                }
            }
        }
    }
