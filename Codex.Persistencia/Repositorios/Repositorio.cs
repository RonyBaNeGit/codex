using CPM.Codex.Aplicacion.Repositorios;
using CPM.Codex.Persistencia.Configuracion;
using CPM.Comun.Arquitectura.DTOs;
using CPM.Datos.SqlServer.Microsoft;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CPM.Codex.Persistencia.Repositorios
{
    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public class Repositorio : RepositorioSqlServer, IRepositorio
    {
        #region Variables

        /// <summary>
        /// Listado de procedimientos almacenados.
        /// </summary>
        private readonly ProcedimientosAlmacenados procedimientos;

        /// <summary>
        /// Proporciona los métodos para el registro de trazabilidad.
        /// </summary>
        private readonly ILogger logger;

        #endregion

        #region Constructores

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="Repositorio"/>.
        /// </summary>
        /// <param name="trazabilidadDTO">Proporciona información de los parámetros de la petición actual.</param>
        /// <param name="dbConfiguracion">Contiene configuraciones relacionadas con la base de datos.</param>
        /// <param name="logger">Proporciona los métodos para el registro de trazabilidad.</param>
        public Repositorio(TrazabilidadDTO trazabilidadDTO, IOptions<DbConfiguracion> dbConfiguracion, ILogger<Repositorio> logger)
           : base(dbConfiguracion.Value.Cadenas.CadenaConexion)
        {
            this.procedimientos = dbConfiguracion.Value.Procedimientos;
            this.logger = logger;
            this.logger.BeginScope(new
            {
                IdTransaccion = trazabilidadDTO.IdTransaccion,
                Usuario = trazabilidadDTO.Usuario,
            });
        }

        #endregion

        #region Métodos Públicos

        #endregion
    }
}
