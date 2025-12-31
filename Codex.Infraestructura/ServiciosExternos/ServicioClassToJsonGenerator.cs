namespace CPM.Codex.Infraestructura.ServiciosExternos
{
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using CPM.Codex.Aplicacion.Contratos;
    using global::CPM.Codex.Dominio.Modelos;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 12:54:49.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class ServicioClassToJsonGenerator : IServicioClassToJsonGenerator
    {
        /// <summary>
        /// sdfdsfdf.
        /// </summary>
        /// <param name="model">eee.</param>
        /// <param name="rootClassName">ggg.</param>
        /// <param name="pretty">e4ee.</param>
        /// <returns>gggr.</returns>
        /// <exception cref="InvalidOperationException">ergg.</exception>
        public string GenerateSampleJson(CsModelMap model, string rootClassName, bool pretty)
        {
            if (!model.Contains(rootClassName))
            {
                throw new InvalidOperationException($"No se encontró la clase raíz '{rootClassName}'.");
            }

            var visited = new HashSet<string>(StringComparer.Ordinal);
            var node = BuildObject(model, rootClassName, visited);

            var options = new JsonSerializerOptions { WriteIndented = pretty };
            return node.ToJsonString(options);
        }

        /// <summary>
        /// dfsdfdsfs.
        /// </summary>
        /// <param name="model">jjyjy.</param>
        /// <param name="className">yyyy.</param>
        /// <param name="visited">kjkjk.</param>
        /// <returns>vfvfv.</returns>
        private static JsonObject BuildObject(CsModelMap model, string className, HashSet<string> visited)
        {
            if (visited.Contains(className))
            {
                return new JsonObject(); // evita ciclos A->B->A
            }

            visited.Add(className);

            if (!model.TryGet(className, out var cls))
            {
                visited.Remove(className);
                return new JsonObject();
            }

            var obj = new JsonObject();

            foreach (var kv in cls.Properties)
            {
                var prop = kv.Value;
                var jsonName = ToCamel(prop.Name);

                if (prop.Type.IsNullable)
                {
                    obj[jsonName] = JsonValue.Create((string?)null);
                    continue;
                }

                obj[jsonName] = BuildValue(model, prop.Type, visited);
            }

            visited.Remove(className);
            return obj;
        }

        /// <summary>
        /// sdfdfdee.
        /// </summary>
        /// <param name="model">efwefef.</param>
        /// <param name="type">rgrs.</param>
        /// <param name="visited">efewef.</param>
        /// <returns>guut.</returns>
        private static JsonNode? BuildValue(CsModelMap model, CsTypeRef type, HashSet<string> visited)
        {
            // Si llega nullable aquí, emitimos null (por seguridad)
            if (type.IsNullable)
            {
                return JsonValue.Create((string?)null);
            }

            var t = type.Name;

            if (CsKnownTypes.IsString(t))
            {
                return JsonValue.Create(string.Empty);
            }

            if (CsKnownTypes.IsPrimitive(t))
            {
                return PrimitiveDefault(t);
            }

            if (CsKnownTypes.IsCommonStruct(t))
            {
                return t == "DateTime"
                    ? JsonValue.Create(DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"))
                    : JsonValue.Create(Guid.NewGuid().ToString());
            }

            if (CsKnownTypes.IsObject(t))
            {
                return new JsonObject();
            }

            // List<T>
            if (CsKnownTypes.IsList(t) && type.GenericArgs.Count == 1)
            {
                var inner = type.GenericArgs[0];
                return new JsonArray { BuildValue(model, inner, visited) };
            }

            // Clase propia
            if (model.Contains(t))
            {
                return BuildObject(model, t, visited);
            }

            // Desconocido: string
            return JsonValue.Create(string.Empty);
        }

        /// <summary>
        /// sdsadd.
        /// </summary>
        /// <param name="t">fghgh.</param>
        /// <returns>thh.</returns>
        private static JsonNode PrimitiveDefault(string t) =>
            t switch
            {
                "bool" => JsonValue.Create(false),
                "byte" or "sbyte" or "short" or "ushort" or "int" or "uint" or "long" or "ulong" => JsonValue.Create(0),
                "float" or "double" => JsonValue.Create(0.0),
                "decimal" => JsonValue.Create(0.0m),
                _ => JsonValue.Create(string.Empty),
            };

        /// <summary>
        /// fewfefe.
        /// </summary>
        /// <param name="s">aaa.</param>
        /// <returns>gggg.</returns>
        private static string ToCamel(string s) =>
            string.IsNullOrEmpty(s) ? s : char.ToLowerInvariant(s[0]) + s[1..];
    }
}
