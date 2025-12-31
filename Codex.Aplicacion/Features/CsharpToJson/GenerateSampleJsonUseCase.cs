namespace CPM.Codex.Aplicacion.Features.CsharpToJson
{
    using CPM.Codex.Aplicacion.Contratos;
    using CPM.Codex.Dominio.Features.CsharpToJson;
    using CPM.Codex.Dominio.Modelos.Features.CsharpToJson;
    using static CPM.Codex.Aplicacion.Contratos.IServicioClassToJsonGenerator;
    using static CPM.Codex.Aplicacion.Contratos.IServicioCSharpValidator;
    using static CPM.Codex.Aplicacion.Contratos.IServicioCsModelParser;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 12:34:05.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public class GenerateSampleJsonUseCase
    {
        /// <summary>
        /// wfwefewf.
        /// </summary>
        private readonly IServicioCSharpValidator validatorI;

        /// <summary>
        /// fsdfd.
        /// </summary>
        private readonly IServicioCsModelParser parserI;

        /// <summary>
        /// sdfdf.
        /// </summary>
        private readonly IServicioClassToJsonGenerator generatorI;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenerateSampleJsonUseCase"/> class.
        /// </summary>
        /// <param name="validator">sdfdsfd.</param>
        /// <param name="parser">sdfdsf.</param>
        /// <param name="generator">weef.</param>
        public GenerateSampleJsonUseCase(
             IServicioCSharpValidator validator,
             IServicioCsModelParser parser,
             IServicioClassToJsonGenerator generator)
        {
            validatorI = validator ?? throw new ArgumentNullException(nameof(validator));
            parserI = parser ?? throw new ArgumentNullException(nameof(parser));
            generatorI = generator ?? throw new ArgumentNullException(nameof(generator));
        }

        /// <summary>
        /// dsfsdfds.
        /// </summary>
        /// <param name="request">efwef.</param>
        /// <returns>weff.</returns>
        public GenerateSampleJsonResponse Execute(GenerateSampleJsonRequest request)
        {
            if (request is null)
            {
                return GenerateSampleJsonResponse.Fail("Solicitud inválida.");
            }

            if (string.IsNullOrWhiteSpace(request.CsharpCode))
            {
                return GenerateSampleJsonResponse.Fail("Proporciona una clase C#.");
            }

            var root = string.IsNullOrWhiteSpace(request.RootClassName)
                ? "Root"
                : request.RootClassName.Trim();

            var validation = validatorI.Validate(request.CsharpCode);
            if (!validation.IsValid)
            {
                return GenerateSampleJsonResponse.Fail($"C# inválido: {validation.Error}");
            }

            try
            {
                var model = parserI.Parse(request.CsharpCode);

                // Validación de existencia de clase raíz (rápida y clara para UI)
                if (!model.Contains(root))
                {
                    return GenerateSampleJsonResponse.Fail($"No se encontró la clase raíz '{root}'.");
                }

                var json = generatorI.GenerateSampleJson(model, root, request.Pretty);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return GenerateSampleJsonResponse.Fail("No fue posible generar el JSON.");
                }

                return GenerateSampleJsonResponse.Ok(json);
            }
            catch (Exception ex)
            {
                // La UI decide si muestra ex completo o solo mensaje
                return GenerateSampleJsonResponse.Fail($"Error al procesar: {ex.Message}");
            }
        }
    }
}
