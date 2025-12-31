namespace CPM.Codex.Aplicacion.ServiciosOrquestacion
{
    using System.Text.Json;
    using CPM.Codex.Aplicacion.Contratos;
    using CPM.Codex.Dominio.Helper; // aquí deben vivir JsonSchemaParser y CodeGenerator
    using CPM.Codex.Dominio.Modelos.Features.JsonToCsharp;
    using CPM.Codex.Dominio.Modelos.Sealed;

    /// <summary>
    /// asdsad.
    /// </summary>
    public sealed class OrquestadorJsonCsharp : IOrquestadorJsonCsharp
    {
        /// <summary>
        /// wefwef.
        /// </summary>
        private readonly IServicioDescriptionProvider descriptionProvider;

        /// <summary>
        /// gfdgfg.
        /// </summary>
        private readonly IServicioUserSettingsStore userSettingsStore;

        /// <summary>
        /// ergrg.
        /// </summary>
        /// <param name="descriptionProvider">ggg.</param>
        /// <param name="userSettingsStore">ggf.</param>
        public OrquestadorJsonCsharp(
            IServicioDescriptionProvider descriptionProvider,
            IServicioUserSettingsStore userSettingsStore)
        {
            this.descriptionProvider = descriptionProvider;
            this.userSettingsStore = userSettingsStore;
        }

        /// <summary>
        /// wefef.
        /// </summary>
        /// <param name="request">fff.</param>
        /// <returns>sdff.</returns>
        public async Task<GenerarClasesDesdeJsonResponse> GenerarClasesAsync(GenerarClasesDesdeJsonRequest request)
        {
            try
            {
                if (request is null)
                {
                    return GenerarClasesDesdeJsonResponse.Fail("Request inválido.");
                }

                if (string.IsNullOrWhiteSpace(request.Namespace))
                {
                    return GenerarClasesDesdeJsonResponse.Fail("El Namespace es obligatorio.");
                }

                if (string.IsNullOrWhiteSpace(request.ClassName))
                {
                    return GenerarClasesDesdeJsonResponse.Fail("El Class name es obligatorio.");
                }

                if (string.IsNullOrWhiteSpace(request.AuthorName))
                {
                    return GenerarClasesDesdeJsonResponse.Fail("El Autor es obligatorio.");
                }

                if (string.IsNullOrWhiteSpace(request.AuthorId))
                {
                    return GenerarClasesDesdeJsonResponse.Fail("El ID es obligatorio.");
                }

                if (string.IsNullOrWhiteSpace(request.Json))
                {
                    return GenerarClasesDesdeJsonResponse.Fail("Proporciona un JSON de entrada.");
                }

                try
                {
                    using var parseo = JsonDocument.Parse(request.Json);
                }
                catch (Exception ex)
                {
                    return GenerarClasesDesdeJsonResponse.Fail($"JSON inválido: {ex.Message}");
                }

                var author = $"{request.AuthorName.Trim()} ({request.AuthorId.Trim()})";

                var settings = await userSettingsStore.LoadAsync() ?? new UserSettings();
                var useAi = request.UseAiDescriptions && !string.IsNullOrWhiteSpace(settings.PoeApiKey);

                var classes = await Task.Run(() =>
                    JsonSchemaParser.FromSample(request.Json, request.ClassName.Trim()));

                await descriptionProvider.PopulateDescriptionsAsync(classes, useAi);

                var code = await Task.Run(() =>
                    CodeGenerator.GenerateClasses(request.Namespace.Trim(), author, classes));

                if (string.IsNullOrWhiteSpace(code))
                {
                    return GenerarClasesDesdeJsonResponse.Fail("No se generó código.");
                }

                return GenerarClasesDesdeJsonResponse.Ok(code);
            }
            catch (Exception ex)
            {
                return GenerarClasesDesdeJsonResponse.Fail($"Error: {ex.Message}");
            }
        }
    }
}
