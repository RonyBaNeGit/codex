namespace CPM.Codex.Dominio.Modelos.Sealed
{
    using System;

    /// <summary>
    /// dfgdfg.
    /// </summary>
    public sealed class DescriptionGlossaryData
    {
        /// <summary>
        /// bbfg.
        /// </summary>
        public Dictionary<string, string> ClassDescriptions { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// erggrg.
        /// </summary>
        public Dictionary<string, string> PropertyDescriptions { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// ergrg.
        /// </summary>
        public Dictionary<string, string> GenericPropertyDescriptions { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);
    }
}
