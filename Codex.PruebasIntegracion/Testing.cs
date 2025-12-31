namespace CPM.Codex.PruebasIntegracion
{
    using System.Reflection;
    using CPM.Codex.Aplicacion.Extensiones;
    using CPM.Codex.Dominio.Extensiones;
    using CPM.Codex.Infraestructura.Extensiones;
    using CPM.Comun.Arquitectura.DTOs;
    using CPM.Extensiones.Configuracion.Core.Configuracion;
    using CPM.Extensiones.Configuracion.Core.Enumerados;
    using CPM.Extensiones.Configuracion.Core.Extensiones;
    using CPM.Logging.Xml.Extensiones;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using NUnit.Framework;

    /// <summary>
    /// Propósito: Implementa los métodos que se llaman una vez antes y después de ejecutar cualquier prueba secundaria.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    [SetUpFixture]
    public class Testing
    {
        #region Variables

        /// <summary>
        /// Representa la raíz de una jerarquía Microsoft.Extensions.Configuration.IConfiguration.
        /// </summary>
        private static IConfiguration? configuration;

        /// <summary>
        /// Una fábrica para crear instancias de Microsoft.Extensions.DependencyInjection.IServiceScope,
        /// que se utiliza para crear servicios dentro de un alcance.
        /// </summary>
        private static IServiceScopeFactory? scopeFactory;

        #endregion

        #region Métodos Estáticos Públicos

        #endregion

        #region Métodos Públicos

        /// <summary>
        /// Método que se llama una vez para realizar la configuración antes de ejecutar cualquier prueba secundaria.
        /// </summary>
        /// <returns>Representa una operación asíncrona.</returns>
        [OneTimeSetUp]
        public async Task RunBeforeAnyTests()
        {
            var builder = this.CreateBuilder();
            var services = new ServiceCollection();

            // 1. Carga configuración base de la aplicación.
            AssemblyName assemblyName = Assembly.GetExecutingAssembly().GetName();
            builder.AgregarConfiguracionInicial(new Dictionary<string, string?>()
            {
                { "Aplicacion:TipoAplicacion", TipoAplicacion.WebServer.ToString() },
                { "Aplicacion:Titulo", "Codex" },
                { "Aplicacion:NombreAplicacion", assemblyName.Name!.Split('.').Length > 1 ? assemblyName.Name.Split('.')[1] : assemblyName.Name },
                { "Aplicacion:Version", assemblyName.Version!.ToString() },
            });
            configuration = builder.Build();

            // Inicializar logger.
            var logger = services.RegistrarLoggerFactory(configuration).CreateLogger<Testing>();
            logger.BeginScope(new { IdTransaccion = Guid.NewGuid().ToString().ToUpper(), Usuario = "SISTEMA" });

            // Obtener valores variables de ambiente a configuración y agregar a la sección ServiciosExternos.
            builder.AgregarVariablesEntorno(configuration, logger);

            // Modificar prioridad de archivos appsettings.{ENVIRONMENT}.json
            builder.ModificarPrioridadConfiguracion();
            configuration = builder.Build();

            // Se obtiene la configuración básica de las secciones Aplicacion, y ServiciosExternos.
            var aplicacion = new AplicacionBase();
            var serviciosExternos = new ServiciosExternosBase();
            configuration.GetSection("Aplicacion").Bind(aplicacion);
            configuration.GetSection("ServiciosExternos").Bind(serviciosExternos);

            // Registro de Configuración semilla, palabra clave y prefijo desde el servicio de seguridad.
            services.AddHttpClient();
            await builder.AgregarConfiguracionSeguridad(aplicacion, serviciosExternos, logger);

            // Registro de configuración adicional (COMMUNICATOR, REACHCORE, VERITAN, etc).
            //// await builder.Configuration.AgregarConfiguracionSeguridad(aplicacion, serviciosExternos, 1, typeof(Communicator), logger);

            // Carga del archivo appsettings alojado en el servicio de seguridad.
            await builder.AgregarArchivoJson(aplicacion, serviciosExternos, logger);
            configuration = builder.Build();

            // 2. Registro de Configuración común para cualquier tipo de solución (API,WST,WEB).
            //// builder.Services.Configure<Communicator>(configuration.GetSection(nameof(Communicator)));

            // 3. Configuración especifica para procesos de negocio.
            // CPM.Codex.Dominio
            services.RegistrarMapeosDominio();

            // CPM.Codex.Aplicacion
            services.RegistrarConfiguracionAplicacion(configuration, logger)
                    .RegistrarMapeosAplicacion()
                    .RegistrarValidadoresAplicacion();

            // CPM.Codex.Infraestructura
            // Configuración capa Infraestructura.
            services.RegistrarConfiguracionInfraestructura(configuration, logger)
                    .RegistrarServiciosInfraestructura();

            // CPM.Codex.Persistencia
            ////services.RegistrarConfiguracionPersistencia(configuration, logger)
            ////        .RegistrarRepositoriosPersistencia();

            services.AddScoped(sp =>
            {
                return new TrazabilidadDTO()
                {
                    Usuario = Environment.UserName.ToUpper(),
                    IdTransaccion = Guid.NewGuid().ToString().ToUpper(),
                };
            });

            services.RegistrarServiciosOrquestacion();
            scopeFactory = services.BuildServiceProvider().GetService<IServiceScopeFactory>();
            ////ValidarBaseDatos();
        }

        /// <summary>
        /// Método que se llamará una vez después de que se hayan ejecutado todas las pruebas secundarias. 
        /// Se garantiza que se llamará al método, incluso si se produce una excepción.
        /// </summary>
        [OneTimeTearDown]
        public void RunAfterAnyTests()
        {
        }

        #endregion

        #region Métodos Privados

        /// <summary>
        /// Inicializa una nueva instancia de la clase Microsoft.AspNetCore.Builder.WebApplicationBuilder
        /// con valores predeterminados preconfigurados.
        /// </summary>
        /// <returns>Representa un tipo utilizado para crear la configuración de la aplicación.</returns>
        private IConfigurationBuilder CreateBuilder()
        {
            return new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", false, false)
            .AddJsonFile("appsettings.Development.json", true, false);
        }

        /////// <summary>
        /////// Valida la conexión a las bases de datos de la solución.
        /////// </summary>
        ////private void ValidarBaseDatos()
        ////{
        ////    using IServiceScope scope = scopeFactory!.CreateScope();
        ////    CadenasConexion context = scope.ServiceProvider.GetRequiredService<IOptions<DbConfiguracion>>().Value.Cadenas;
        ////    this.ValidarConexion(context!.CadenaConexion);
        ////}

        /////// <summary>
        /////// Valida la conexión a la base de datos especificada.
        /////// </summary>
        /////// <param name="cadena">Cadena de conexión de la base de datos.</param>
        ////private void ValidarConexion(string cadena)
        ////{
        ////    using SqlConnection conexionSQL = new SqlConnection(cadena);
        ////    conexionSQL.Open();
        ////}

        #endregion
    }
}
