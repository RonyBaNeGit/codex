namespace CPM.Codex.Dominio.Modelos
{
    /// <summary>
    /// Representa un tipo C# ya normalizado (sin "System.", sin "global::", etc.)
    /// y con información mínima para generación (nullable, genéricos, etc.).
    /// Fecha de creación: 15/12/2025 11:33:28.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class CsTypeRef
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CsTypeRef"/> class.
        /// </summary>
        /// <param name="name">asdsad.</param>
        /// <param name="isNullable">asdsd.</param>
        /// <param name="genericArgs">asdssd.</param>
        public CsTypeRef(string name, bool isNullable = false, IReadOnlyList<CsTypeRef>? genericArgs = null)
        {
            Name = string.IsNullOrWhiteSpace(name)
                ? throw new ArgumentException("El nombre del tipo es obligatorio.", nameof(name))
                : name.Trim();

            IsNullable = isNullable;
            GenericArgs = genericArgs ?? Array.Empty<CsTypeRef>();
        }

        /// <summary>
        /// Nombre del tipo base (ej. "string", "int", "List", "Persona").
        /// Para List&lt;T&gt;, Name sería "List".
        /// </summary>
        public string Name { get; }

        /// <summary>Indica si el tipo es nullable (ej. int?, DateTime?, string?).</summary>
        public bool IsNullable { get; }

        /// <summary>Argumentos genéricos (ej. List&lt;T&gt; tiene 1).</summary>
        public IReadOnlyList<CsTypeRef> GenericArgs { get; }

        /// <summary>
        /// sdasdsd.
        /// </summary>
        /// <returns>asdsd.</returns>
        public override string ToString()
        {
            if (GenericArgs.Count == 0)
            {
                return Name + (IsNullable ? "?" : string.Empty);
            }

            return $"{Name}<{string.Join(", ", GenericArgs)}>{(IsNullable ? "?" : string.Empty)}";
        }
    }
}
