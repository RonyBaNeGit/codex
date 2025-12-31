namespace CPM.Codex.Dominio.Modelos
{
    /// <summary>
    /// Catálogo de tipos conocidos para decisiones de generación (JSON defaults).
    /// Mantén esto en Core porque es “conocimiento del dominio” de tu herramienta.
    /// Fecha de creación: 15/12/2025 11:44:45.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public static class CsKnownTypes
    {
        /// <summary>
        /// dsfdsf.
        /// </summary>
        public static readonly HashSet<string> Primitives = new(StringComparer.Ordinal)
        {
            "bool", "byte", "sbyte", "short", "ushort", "int", "uint", "long", "ulong",
            "float", "double", "decimal",
        };

        /// <summary>Convención: List&lt;T&gt; en tu modelo se representa como CsTypeRef(Name="List", GenericArgs[0]=T).</summary>
        /// <param name="typeName">asdad.</param>
        /// <returns>dadsada.</returns>
        public static bool IsPrimitive(string typeName) => Primitives.Contains(typeName);

        /// <summary>Convención: List&lt;T&gt; en tu modelo se representa como CsTypeRef(Name="List", GenericArgs[0]=T).</summary>
        /// <param name="typeName">asdad.</param>
        /// <returns>dadsada.</returns>
        public static bool IsString(string typeName) => string.Equals(typeName, "string", StringComparison.Ordinal);

        /// <summary>Convención: List&lt;T&gt; en tu modelo se representa como CsTypeRef(Name="List", GenericArgs[0]=T).</summary>
        /// <param name="typeName">asdad.</param>
        /// <returns>dadsada.</returns>
        public static bool IsObject(string typeName) => string.Equals(typeName, "object", StringComparison.Ordinal);

        /// <summary>Convención: List&lt;T&gt; en tu modelo se representa como CsTypeRef(Name="List", GenericArgs[0]=T).</summary>
        /// <param name="typeName">asdad.</param>
        /// <returns>dadsada.</returns>
        public static bool IsCommonStruct(string typeName) => typeName is "DateTime" or "Guid";

        /// <summary>Convención: List&lt;T&gt; en tu modelo se representa como CsTypeRef(Name="List", GenericArgs[0]=T).</summary>
        /// <param name="typeName">asdad.</param>
        /// <returns>dadsada.</returns>
        public static bool IsList(string typeName) => string.Equals(typeName, "List", StringComparison.Ordinal);
    }
}
