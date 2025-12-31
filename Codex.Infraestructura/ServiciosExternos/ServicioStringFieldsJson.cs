namespace CPM.Codex.Infraestructura.ServiciosExternos
{
    using System.Text.Json;
    using CPM.Codex.Aplicacion.Features.StringFields;
    using CPM.Codex.Dominio.Modelos.Features.StringFields;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 16:03:17.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class ServicioStringFieldsJson : IServicioStringFieldsJson
    {
        /// <summary>
        /// asdsd.
        /// </summary>
        /// <param name="request">hhh.</param>
        /// <returns>ggg.</returns>
        /// <exception cref="InvalidOperationException">fff.</exception>
        public string GenerarJson(GenerateStringFieldsJsonRequest request)
        {
            var raw = request.RawFields ?? string.Empty;

            var lines = raw
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (lines.Count == 0)
            {
                throw new InvalidOperationException("Ingresa al menos un nombre de campo.");
            }

            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var field in lines)
            {
                dict[field] = string.Empty;
            }

            return JsonSerializer.Serialize(dict, new JsonSerializerOptions
            {
                WriteIndented = request.Pretty,
            });
        }
    }
}