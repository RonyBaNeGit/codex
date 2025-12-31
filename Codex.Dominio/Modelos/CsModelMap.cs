namespace CPM.Codex.Dominio.Modelos
{
    /// <summary>
    /// Mapa de clases detectadas. Facilita búsquedas por nombre.
    /// Fecha de creación: 15/12/2025 11:35:52.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class CsModelMap
    {
        /// <summary>
        /// sdfsdf.
        /// </summary>
        private readonly Dictionary<string, CsClassInfo> classes =
            new(StringComparer.Ordinal);

        /// <summary>
        /// sdfsdf.
        /// </summary>
        public IReadOnlyDictionary<string, CsClassInfo> Classes => classes;

        /// <summary>
        /// sdfsdf.
        /// </summary>
        /// <param name="cls">asdsad.</param>
        public void Add(CsClassInfo cls)
        {
            if (cls is null)
            {
                throw new ArgumentNullException(nameof(cls));
            }

            classes[cls.Name] = cls;
        }

        /// <summary>
        /// sdfsdf.
        /// </summary>
        /// <param name="className">sadsa.</param>
        /// <param name="cls">sadsd.</param>
        /// <returns>ddd.</returns>
        public bool TryGet(string className, out CsClassInfo cls) =>
            classes.TryGetValue(className, out cls!);

        /// <summary>
        /// asdsadsa.
        /// </summary>
        /// <param name="className">dsfds.</param>
        /// <returns>dfgfdg.</returns>
        public bool Contains(string className) => classes.ContainsKey(className);
    }
}