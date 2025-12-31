namespace CPM.Codex.Infraestructura.ServiciosExternos
{
    using CPM.Codex.Aplicacion.Contratos;
    using CPM.Codex.Dominio.Modelos;
    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.CodeAnalysis.CSharp.Syntax;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 12:50:56.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class ServicioCsModelParserRoslyn : IServicioCsModelParser
    {
        /// <summary>
        /// fsdfdsfdf.
        /// </summary>
        /// <param name="csharpSource">qwdwqdwd.</param>
        /// <returns>ergrg.</returns>
        /// <exception cref="ArgumentException">ergerg.</exception>
        /// <exception cref="InvalidOperationException">fff.</exception>
        public CsModelMap Parse(string csharpSource)
        {
            if (string.IsNullOrWhiteSpace(csharpSource))
            {
                throw new ArgumentException("El código C# está vacío.", nameof(csharpSource));
            }

            var tree = CSharpSyntaxTree.ParseText(csharpSource);
            var root = tree.GetCompilationUnitRoot();

            var classDecls = root.DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
                .Where(c => c.Modifiers.Any(m => m.IsKind(SyntaxKind.PublicKeyword)))
                .ToList();

            if (classDecls.Count == 0)
            {
                throw new InvalidOperationException("No se encontraron clases públicas en el código C#.");
            }

            var map = new CsModelMap();

            foreach (var cls in classDecls)
            {
                var className = cls.Identifier.ValueText?.Trim();
                if (string.IsNullOrWhiteSpace(className))
                {
                    continue;
                }

                var classInfo = new CsClassInfo(className);

                var props = cls.Members
                    .OfType<PropertyDeclarationSyntax>()
                    .Where(p => p.Modifiers.Any(m => m.IsKind(SyntaxKind.PublicKeyword)));

                foreach (var prop in props)
                {
                    var propName = prop.Identifier.ValueText?.Trim();
                    if (string.IsNullOrWhiteSpace(propName))
                    {
                        continue;
                    }

                    var rawType = CleanType(prop.Type.ToString());
                    var typeRef = ParseType(rawType);

                    classInfo.AddProperty(new CsPropertyInfo(propName, typeRef));
                }

                map.Add(classInfo);
            }

            return map;
        }

        /// <summary>
        /// fwfewf.
        /// </summary>
        /// <param name="rawType">asdd.</param>
        /// <returns>sdfsdf.</returns>
        private static string CleanType(string rawType)
        {
            if (string.IsNullOrWhiteSpace(rawType))
            {
                return "object";
            }

            return rawType
                .Replace("global::", string.Empty, StringComparison.Ordinal)
                .Replace("System.Collections.Generic.", string.Empty, StringComparison.Ordinal)
                .Replace("System.", "string.Empty StringComparison.Ordinal")
                .Replace(" ", string.Empty, StringComparison.Ordinal)
                .Trim();
        }

        /// <summary>
        /// Convierte "Listint?" -> CsTypeRef(Name="List", GenericArgs=[CsTypeRef("int", true)])
        /// Convierte "string?" -> CsTypeRef("string", true)
        /// Convierte "MiClase" -> CsTypeRef("MiClase", false).
        /// </summary>
        /// <param name="typeText">asddd.</param>
        /// <returns>dsfff.</returns>
        private static CsTypeRef ParseType(string typeText)
        {
            if (string.IsNullOrWhiteSpace(typeText))
            {
                return new CsTypeRef("object");
            }

            var isNullable = typeText.EndsWith("?", StringComparison.Ordinal);
            var withoutNullable = isNullable ? typeText[..^1] : typeText;

            var lt = withoutNullable.IndexOf('<');
            if (lt < 0)
            {
                // No genérico
                return new CsTypeRef(withoutNullable, isNullable);
            }

            // Genérico: Name<...>
            var name = withoutNullable[..lt];
            var inner = withoutNullable[(lt + 1)..^1]; // quita '<' y '>'

            var args = SplitGenericArgs(inner)
                .Select(ParseType)
                .ToArray();

            return new CsTypeRef(name, isNullable, args);
        }

        /// <summary>
        /// asdsd.
        /// </summary>
        /// <param name="input">wwww.</param>
        /// <returns>ffff.</returns>
        private static string[] SplitGenericArgs(string input)
        {
            // Divide "Dictionary<string, List<int?>>" respetando anidación
            if (string.IsNullOrWhiteSpace(input))
            {
                return Array.Empty<string>();
            }

            var result = new System.Collections.Generic.List<string>();
            var depth = 0;
            var start = 0;

            for (var i = 0; i < input.Length; i++)
            {
                var c = input[i];
                if (c == '<')
                {
                    depth++;
                }
                else if (c == '>')
                {
                    depth--;
                }
                else if (c == ',' && depth == 0)
                {
                    result.Add(input[start..i].Trim());
                    start = i + 1;
                }
            }

            result.Add(input[start..].Trim());
            return result.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
        }
    }
}
