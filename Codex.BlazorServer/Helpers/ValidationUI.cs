namespace CPM.Codex.BlazorServer.Helpers
{
    /// <summary>
    /// Propósito: Provee los métodos para mostrar mensajes en las interfaces de usuario para validación de formularios.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public static class ValidationUI
    {
        #region Métodos Estáticos Públicos

        /// <summary>
        /// Devuelve un mensaje de validación para longitud.
        /// </summary>
        /// <param name="longitud">Cantidad máxima de caracteres.</param>
        /// <returns>Mensaje de error.</returns>
        public static string LongitudMaxima(int longitud)
        {
            return $"El campo debe contener máximo {longitud} caracteres.";
        }

        /// <summary>
        /// Devuelve un mensaje de validación para longitud.
        /// </summary>
        /// <param name="longitudMinima">Cantidad mínima de caracteres.</param>
        /// <param name="longitudMaxima">Cantidad máxima de caracteres.</param>
        /// <returns>Mensaje de error.</returns>
        public static string LongitudMaxima(int longitudMinima, int longitudMaxima)
        {
            return $"El campo debe contener mínimo {longitudMinima} y máximo {longitudMaxima} caracteres.";
        }

        /// <summary>
        /// Devuelve un mensaje de validación para rangos.
        /// </summary>
        /// <param name="minimo">Valor mínimo.</param>
        /// <param name="maximo">Valor máximo.</param>
        /// <returns>Mensaje de error.</returns>
        public static string Rango(int minimo, int maximo)
        {
            return $"El campo tiene que estar entre  {minimo} y {maximo}.";
        }

        /// <summary>
        /// Devuelve la descripción del estatus del registro.
        /// </summary>
        /// <param name="estatus">Estatus true Activo, false Inactivo.</param>
        /// <returns>Descripción de estatus.</returns>
        public static string DescripcionEstatus(bool estatus)
        {
            return estatus ? "  Activo" : "Inactivo";
        }

        #endregion
    }
}