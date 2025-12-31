namespace CPM.Codex.BlazorServer.Helpers
{
    using CPM.Codex.BlazorServer.Recursos;
    using Radzen;

    /// <summary>
    /// Propósito: Provee los métodos para mostrar notificaciones en las interfaces de usuario.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public static class NotificacionUI
    {
        #region Constantes

        /// <summary>
        /// Duración de la notificación.
        /// </summary>
        private const int Duracion = 4000;

        /// <summary>
        /// Estilo para las notificaciones.
        /// </summary>
        private const string NotificationStyle = "position: absolute; top: -100px;";

        #endregion

        #region Propiedades

        #endregion

        #region Métodos Estáticos Públicos

        /// <summary>
        /// Muestra una notificación con base del resultado de la ejecución de un proceso.
        /// </summary>
        /// <param name="notificationService">Proporciona los métodos para mostrar notificaciones.</param>
        /// <param name="mensaje">Mensaje para el usuario.</param>
        public static void MostrarNotificacionAdvertencia(NotificationService notificationService, string mensaje)
        {
            notificationService!.Notify(MensajeAdvertencia(mensaje));
        }

        /// <summary>
        /// Muestra una notificación con base del resultado de la ejecución de un proceso.
        /// </summary>
        /// <param name="notificationService">Proporciona los métodos para mostrar notificaciones.</param>
        /// <param name="mensaje">Mensaje para el usuario.</param>
        public static void MostrarNotificacionCorrecta(NotificationService notificationService, string mensaje)
        {
            notificationService!.Notify(MensajeCorrecto(mensaje));
        }

        /// <summary>
        /// Muestra una notificación con base del resultado de la ejecución de un proceso.
        /// </summary>
        /// <param name="notificationService">Proporciona los métodos para mostrar notificaciones.</param>
        /// <param name="mensaje">Mensaje para el usuario.</param>
        public static void MostrarNotificacionError(NotificationService notificationService, string mensaje)
        {
            notificationService!.Notify(MensajeError(mensaje));
        }

        /// <summary>
        /// Muestra una notificación de advertencia.
        /// </summary>
        /// <param name="mensaje">Mensaje para el usuario.</param>
        /// <returns>Instancia de la clase <see cref="NotificationMessage"/>.</returns>
        public static NotificationMessage MensajeAdvertencia(string mensaje)
        {
            return new NotificationMessage { Severity = NotificationSeverity.Warning, Summary = "¡Atención!", Detail = mensaje, Duration = Duracion, CloseOnClick = true };
        }

        /// <summary>
        /// Muestra una notificación cuándo una acción se ha ejecutado correctamente.
        /// </summary>
        /// <param name="mensaje">Mensaje para el usuario.</param>
        /// <returns>Instancia de la clase <see cref="NotificationMessage"/>.</returns>
        public static NotificationMessage MensajeCorrecto(string mensaje)
        {
            return new NotificationMessage { Severity = NotificationSeverity.Success, Summary = "¡Correcto!", Detail = mensaje, Duration = Duracion, CloseOnClick = true };
        }

        /// <summary>
        /// Muestra una notificación de error.
        /// </summary>
        /// <param name="mensaje">Mensaje para el usuario.</param>
        /// <returns>Instancia de la clase <see cref="NotificationMessage"/>.</returns>
        public static NotificationMessage MensajeError(string mensaje)
        {
            return new NotificationMessage { Severity = NotificationSeverity.Error, Summary = "¡Error!", Detail = mensaje, Duration = Duracion, CloseOnClick = true };
        }

        /// <summary>
        /// Muestra una notificación informativo.
        /// </summary>
        /// <param name="mensaje">Mensaje para el usuario.</param>
        /// <returns>Instancia de la clase <see cref="NotificationMessage"/>.</returns>
        public static NotificationMessage MensajeInformativo(string mensaje)
        {
            return new NotificationMessage { Severity = NotificationSeverity.Info, Summary = "¡Información!", Detail = mensaje, Duration = Duracion, CloseOnClick = true };
        }

        /// <summary>
        ///  Devuelve el mensaje que se mostrará cuándo se este cargando información en los componentes de la interfaz de usuario.
        /// </summary>
        /// <param name="isLoading">Indica si se está cargando información en la interfaz.</param>
        /// <param name="registros">Registros encontrados.</param>
        /// <returns>Descripción del mensaje.</returns>
        public static string CargandoInformacion(bool isLoading, int? registros = 0)
        {
            return isLoading ? Mensajes.CargandoInformacion : $"Registros encontrados {registros ?? 0}";
        }

        /// <summary>
        ///  Devuelve el mensaje que se mostrará cuándo no se encuentre información para mostrar.
        /// </summary>
        /// <param name="isLoading">Indica si se está cargando información en la interfaz.</param>
        /// <returns>Descripción del mensaje.</returns>
        public static string NoExisteInformacion(bool isLoading)
        {
            return isLoading ? string.Empty : Mensajes.NoExisteInformacion;
        }

        #endregion
    }
}