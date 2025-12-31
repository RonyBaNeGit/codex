namespace CPM.Codex.Infraestructura.Configuracion
{
    using CPM.Extensiones.Configuracion.Core.Configuracion;

    /// <summary>
    /// Propósito: Parámetros de la sección ServiciosExternos en la Configuración que contiene el listado url de servicios externos y tokens
    /// definidos en el appsettings o variables de entorno del sistema.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public class ServiciosExternos : ServiciosExternosBase
    {
        #region Constantes

        /// <summary>
        /// Nombre de la sección en el archivo de configuración.
        /// </summary>
        public const string Seccion = nameof(ServiciosExternos);

        #endregion

        #region Constructores

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="ServiciosExternos"/>.
        /// </summary>
        public ServiciosExternos()
            : base()
        {
        }

        #endregion
    }
}
