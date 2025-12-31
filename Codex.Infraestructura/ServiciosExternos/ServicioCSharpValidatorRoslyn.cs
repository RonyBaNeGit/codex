namespace CPM.Codex.Infraestructura.ServiciosExternos
{
    using System;
    using System.Linq;
    using CPM.Codex.Aplicacion.Contratos;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using static CPM.Codex.Aplicacion.Contratos.IServicioCSharpValidator;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class ServicioCSharpValidatorRoslyn : IServicioCSharpValidator
    {
        /// <summary>
        /// sdfdf.
        /// </summary>
        /// <param name="code">sdfedf.</param>
        /// <returns>sdfdff.</returns>
        public CSharpValidationResult Validate(string code)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(code))
                {
                    return CSharpValidationResult.Fail("No se proporcionó contenido.");
                }

                var tree = CSharpSyntaxTree.ParseText(code);
                var diags = tree.GetDiagnostics()
                                .Where(d => d.Severity == DiagnosticSeverity.Error)
                                .ToList();

                if (diags.Count == 0)
                {
                    return CSharpValidationResult.Ok();
                }

                var d = diags[0];
                var span = d.Location.GetLineSpan();
                var err = $"({span.StartLinePosition.Line + 1},{span.StartLinePosition.Character + 1}) {d.GetMessage()}";
                return CSharpValidationResult.Fail(err);
            }
            catch (Exception ex)
            {
                return CSharpValidationResult.Fail(ex.Message);
            }
        }
    }
}
