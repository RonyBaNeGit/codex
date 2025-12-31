namespace CPM.Codex.Aplicacion.Contratos
{
    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025 12:18:10.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public interface IServicioCSharpValidator
    {
        /// <summary>
        /// asdsd.
        /// </summary>
        /// <param name="code">q    wqw.</param>
        /// <returns>sdfdf.</returns>
        CSharpValidationResult Validate(string code);

        /// <summary>
        /// sdfdsfe.
        /// </summary>
        /// <param name="IsValid">eeee.</param>
        /// <param name="Error">qqq.</param>
        public sealed record CSharpValidationResult(bool IsValid, string? Error)
        {
            /// <summary>
            /// asdasd.
            /// </summary>
            /// <returns>2222.</returns>
            public static CSharpValidationResult Ok() => new(true, null);

            /// <summary>
            /// asdsf.
            /// </summary>
            /// <param name="error">rgergrg.</param>
            /// <returns>rrr.</returns>
            public static CSharpValidationResult Fail(string error) => new(false, error);
        }
    }
}
