namespace CPM.Codex.Aplicacion.Extensiones
{
    using System.Reflection;
    using CPM.Codex.Aplicacion.Configuracion;
    using CPM.Codex.Aplicacion.Mappers;
    using CPM.Codex.Aplicacion.ServiciosOrquestacion;
    using CPM.Extensiones.Configuracion.Core;
    using FluentValidation;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Propósito: Registra la colección de servicios de la capa de Aplicacion.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public static class ServiceCollectionExtension
    {
        /// <summary>
        /// Agregar la configuración de la capa de Aplicación a la colección de configuraciones de la aplicación.
        /// </summary>
        /// <param name="services">Especifica el contrato para una colección descriptores de servicios.</param>
        /// <param name="config">Representa un conjunto de propiedades de configuración de aplicación de clave/valor.</param>
        /// <param name="logger">Proporciona los métodos necesarios para el registro de trazabilidad.</param>
        /// <returns>Colección descriptores de servicios.</returns>
        public static IServiceCollection RegistrarConfiguracionAplicacion(this IServiceCollection services, IConfiguration config, ILogger logger)
        {
            // 1. Configuración general de la solución.
            IConfigurationSection seccion = config.GetSection(Aplicacion.Seccion);
            Aplicacion aplicacion = new Aplicacion();
            seccion.Bind(aplicacion);
            ConfiguracionHelper.ValidarConfiguracionRequerida(aplicacion, logger);
            services.Configure<Aplicacion>(seccion);

            // 2. Configuración para la orquestación de repositorios y servicios externos.
            seccion = config.GetSection(Orquestacion.Seccion);
            Orquestacion orquestacion = new Orquestacion();
            seccion.Bind(orquestacion);
            ConfiguracionHelper.ValidarConfiguracionRequerida(orquestacion, logger);
            services.Configure<Orquestacion>(seccion);
            return services;
        }

        /// <summary>
        /// Agregar la lista de servicios de orquestación de la capa de aplicación a la colección de servicios.
        /// </summary>
        /// <param name="services">Especifica el contrato para una colección de descriptores de servicios.</param>
        /// <returns>Colección de descriptores de servicios.</returns>
        public static IServiceCollection RegistrarServiciosOrquestacion(this IServiceCollection services)
        {
            services.AddScoped<IOrquestadorCshrpJson, OrquestadoCsharpJson>();
            services.AddScoped<IOrquestadorStringFieldsJson, OrquestadorStringFieldsJson>();
            services.AddScoped<IOrquestadorJsonCsharp, OrquestadorJsonCsharp>();
            return services;
        }

        /// <summary>
        /// Agregar la lista de mapeos de modelos y entidades DTO a la colección de servicios de la capa de aplicación.
        /// </summary>
        /// <param name="services">Especifica el contrato para una colección de descriptores de servicios.</param>
        /// <returns>Colección de descriptores de servicios.</returns>
        public static IServiceCollection RegistrarMapeosAplicacion(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(AplicacionProfile));
            return services;
        }

        /// <summary>
        /// Agregar la lista de validadores de modelos y entidades DTO a la colección de servicios de la capa de aplicación.
        /// </summary>
        /// <param name="services">Especifica el contrato para una colección de descriptores de servicios.</param>
        /// <returns>Colección de descriptores de servicios.</returns>
        public static IServiceCollection RegistrarValidadoresAplicacion(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            return services;
        }
    }
}
