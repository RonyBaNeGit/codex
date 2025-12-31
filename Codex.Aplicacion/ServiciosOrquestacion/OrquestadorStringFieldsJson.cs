namespace CPM.Codex.Aplicacion.ServiciosOrquestacion
{
    using CPM.Codex.Aplicacion.Features.StringFields;
    using CPM.Codex.Dominio.Modelos.Features.StringFields;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 16:01:17.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class OrquestadorStringFieldsJson : IOrquestadorStringFieldsJson
    {
        /// <summary>
        /// asdsd.
        /// </summary>
        private readonly IServicioStringFieldsJson servicio;

        /// <summary>
        /// asdsd.
        /// </summary>
        /// <param name="servicio">wwww.</param>
        public OrquestadorStringFieldsJson(IServicioStringFieldsJson servicio)
        {
            this.servicio = servicio;
        }

        /// <summary>
        /// sadsss.
        /// </summary>
        /// <param name="request">fff.</param>
        /// <returns>hhh.</returns>
        public GenerateStringFieldsJsonResponse GenerarJson(GenerateStringFieldsJsonRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RawFields))
            {
                return GenerateStringFieldsJsonResponse.Fail("Ingresa al menos un nombre de campo.");
            }

            try
            {
                var json = servicio.GenerarJson(request);
                return GenerateStringFieldsJsonResponse.Ok(json);
            }
            catch (Exception ex)
            {
                return GenerateStringFieldsJsonResponse.Fail($"Error al generar JSON: {ex.Message}");
            }
        }
    }
}
