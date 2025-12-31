namespace CPM.Codex.Infraestructura.Extensiones
{
    using CPM.Codex.Aplicacion.Contratos;
    using CPM.Codex.Aplicacion.Features.StringFields;
    using CPM.Codex.Infraestructura.Configuracion;
    using CPM.Codex.Infraestructura.ServiciosExternos;
    using CPM.Codex.Infraestructura.ServiciosLocales;
    using CPM.Extensiones.Configuracion.Core;
    using Microsoft.AspNetCore.DataProtection;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Propósito: Registra la colección de servicios de la capa de Infraestructura.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        #region Métodos Estáticos Públicos

        /// <summary>
        /// Agregar la configuración de la capa de Infraestructura a la colección de configuraciones de la aplicación.
        /// </summary>
        /// <param name="services">Especifica el contrato para una colección descriptores de servicios.</param>
        /// <param name="config">Representa un conjunto de propiedades de configuración de aplicación de clave/valor.</param>
        /// <param name="logger">Proporciona los métodos necesarios para el registro de trazabilidad.</param>
        /// <returns>Colección descriptores de servicios.</returns>
        public static IServiceCollection RegistrarConfiguracionInfraestructura(this IServiceCollection services, IConfiguration config, ILogger logger)
        {
            // 1. Configuración de URLs base para servicios externos.
            IConfigurationSection seccion = config.GetSection(ServiciosExternos.Seccion);
            ServiciosExternos serviciosExternos = new ServiciosExternos();
            seccion.Bind(serviciosExternos);
            ConfiguracionHelper.ValidarConfiguracionRequerida(serviciosExternos, logger, propiedadesExcluir: new string[] { "PrefijoVariablesAmbiente", "UrlApiAdministracionAplicaciones", "UrlApiGateway" });
            services.Configure<ServiciosExternos>(seccion);
            return services;
        }

        /// <summary>
        /// Agregar la lista de servicios de la capa de Infraestructura a la colección de servicios de la aplicación.
        /// </summary>
        /// <param name="services">Especifica el contrato para una colección de descriptores de servicios.</param>
        /// <param name="env">sdff.</param>
        /// <returns>Colección de descriptores de servicios.</returns>
        public static IServiceCollection RegistrarServiciosInfraestructura(this IServiceCollection services, IHostEnvironment env)
        {
            var keysPath = Path.Combine(env.ContentRootPath, "App_Data", "DataProtectionKeys");
            Directory.CreateDirectory(keysPath);

            services.AddDataProtection()
                    .PersistKeysToFileSystem(new DirectoryInfo(keysPath))
                    .SetApplicationName("CPM.Codex");

            services.AddScoped<IServicioUserContext, ServicioBrowserUserContext>();

            services.AddScoped<IServicioGlossaryStore, CPM.Codex.Infraestructura.Glosario.ServicioSharedGlossaryStore>();
            services.AddScoped<IServicioUserSettingsStore, ServicioFileUserSettingsStore>();

            services.AddScoped<IServicioDescriptionGlossary, ServicioDescriptionGlossaryService>();
            services.AddScoped<IServicioDescriptionProvider, ServicioDescriptionProvider>();

            // resto
            services.AddScoped<IServicioCSharpValidator, ServicioCSharpValidatorRoslyn>();
            services.AddScoped<IServicioStringFieldsJson, ServicioStringFieldsJson>();
            services.AddScoped<IServicioCsModelParser, ServicioCsModelParserRoslyn>();
            services.AddScoped<IServicioClassToJsonGenerator, ServicioClassToJsonGenerator>();

            return services;
        }

        #endregion
    }
}
