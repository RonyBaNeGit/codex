namespace CPM.Codex.Dominio.Modelos
{
    /// <summary>
    /// Representa una clase C# detectada a partir de código fuente.
    /// Contiene únicamente información estructural (nombre y propiedades).
    /// Fecha de creación: 15/12/2025 11:30:00.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class CsClassInfo
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CsClassInfo"/> class.
        /// </summary>
        /// <param name="name">sdfd.</param>
        public CsClassInfo(string name)
        {
            Name = string.IsNullOrWhiteSpace(name)
                ? throw new ArgumentException("El nombre de la clase es obligatorio.", nameof(name))
                : name.Trim();
        }

        /// <summary>Nombre de la clase (ej. "Persona").</summary>
        public string Name { get; }

        /// <summary>
        /// Propiedades públicas detectadas en la clase.
        /// La llave es el nombre original de la propiedad en C# (PascalCase).
        /// </summary>
        public IDictionary<string, CsPropertyInfo> Properties { get; } =
            new Dictionary<string, CsPropertyInfo>(StringComparer.Ordinal);

        /// <summary>
        /// asdasdsd.
        /// </summary>
        /// <param name="property">asdsad.</param>
        /// <exception cref="ArgumentNullException">sdasds.</exception>
        public void AddProperty(CsPropertyInfo property)
        {
            if (property is null)
            {
                throw new ArgumentNullException(nameof(property));
            }

            Properties[property.Name] = property;
        }
    }
}
