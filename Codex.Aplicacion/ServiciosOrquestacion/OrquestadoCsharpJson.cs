namespace CPM.Codex.Aplicacion.ServiciosOrquestacion
{
    using CPM.Codex.Aplicacion.Contratos;
    using CPM.Codex.Dominio.Features.CsharpToJson;
    using CPM.Codex.Dominio.Modelos.Features.CsharpToJson;
    using CPM.Codex.Dominio.Modelos.Sealed;
    using static CPM.Codex.Aplicacion.Contratos.IServicioClassToJsonGenerator;
    using static CPM.Codex.Aplicacion.Contratos.IServicioCSharpValidator;
    using static CPM.Codex.Aplicacion.Contratos.IServicioCsModelParser;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class OrquestadoCsharpJson : IOrquestadorCshrpJson
    {
        /// <summary>
        /// qwdasdsa.
        /// </summary>
        private readonly IServicioCSharpValidator validatorI;

        /// <summary>
        /// qwdasdsa.
        /// </summary>
        private readonly IServicioCsModelParser parserI;

        /// <summary>
        /// qwdasdsa.
        /// </summary>
        private readonly IServicioClassToJsonGenerator generatorI;

        /// <summary>
        /// asdsad.
        /// </summary>
        /// <param name="validator">dfgfdg.</param>
        /// <param name="parser">wefwef.</param>
        /// <param name="generator">dfgfdfg.</param>
        public OrquestadoCsharpJson(
             IServicioCSharpValidator validator,
             IServicioCsModelParser parser,
             IServicioClassToJsonGenerator generator)
        {
            validatorI = validator;
            parserI = parser;
            generatorI = generator;
        }

        /// <summary>
        /// sdfdsff.
        /// </summary>
        /// <param name="request">fghgfh.</param>
        /// <returns>jjj.</returns>
        public GenerateSampleJsonResponse GenerarJsonEjemplo(GenerateSampleJsonRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CsharpCode))
            {
                return GenerateSampleJsonResponse.Fail("Proporciona una clase C#.");
            }

            var root = string.IsNullOrWhiteSpace(request.RootClassName) ? "Root" : request.RootClassName.Trim();

            var val = validatorI.Validate(request.CsharpCode);
            if (!val.IsValid)
            {
                return GenerateSampleJsonResponse.Fail($"C# inválido: {val.Error}");
            }

            var model = parserI.Parse(request.CsharpCode);

            if (!model.Contains(root))
            {
                return GenerateSampleJsonResponse.Fail($"No se encontró la clase raíz '{root}'.");
            }

            var json = generatorI.GenerateSampleJson(model, root, request.Pretty);
            return GenerateSampleJsonResponse.Ok(json);
        }
    }
}
