namespace CPM.Codex.Dominio.Modelos
{
    /// <summary>
    /// Representa una propiedad pública de una clase C#.
    /// Fecha de creación: 15/12/2025 11:31:50.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class CsPropertyInfo
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CsPropertyInfo"/> class.
        /// </summary>
        /// <param name="name">dasdsd.</param>
        /// <param name="type">asdsad.</param>
        public CsPropertyInfo(string name, CsTypeRef type)
        {
            Name = string.IsNullOrWhiteSpace(name)
                ? throw new ArgumentException("El nombre de la propiedad es obligatorio.", nameof(name))
                : name.Trim();

            Type = type ?? throw new ArgumentNullException(nameof(type));
        }

        /// <summary>Nombre de la propiedad (ej. "FechaAlta").</summary>
        public string Name { get; }

        /// <summary>Tipo de la propiedad (ej. string?, List&lt;int&gt;, MiClase).</summary>
        public CsTypeRef Type { get; }
    }
}