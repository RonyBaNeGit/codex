namespace CPM.Codex.BlazorServer.Extensiones
{
    using CPM.AspNetCore.Autorizacion.Servicios;
    using CPM.BlazorUI.Extensiones;
    using CPM.BlazorUI.Interfaces;
    using CPM.Codex.BlazorServer.Servicios;
    using CPM.Comun.Arquitectura.DTOs;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Propósito: Registra la colección de servicios de la capa de presentación CPM.Codex.BlazorServer.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public static class ServiceCollectionExtension
    {
        #region Métodos Estáticos Públicos

        /// <summary>
        /// Registra la lista de servicios de la capa Blazor Server a la colección de servicios de la aplicación.
        /// </summary>
        /// <param name="services">Especifica el contrato para una colección de descriptores de servicios.</param>
        /// <param name="config">Representa un conjunto de propiedades de configuración de aplicación de clave/valor.</param>
        /// <returns>Colección de descriptores de servicios.</returns>
        public static IServiceCollection RegistrarServiciosBlazorServer(this IServiceCollection services, IConfiguration config)
        {
            // Servicios Radzen Blazor Components.
            services.RegistrarServiciosRadzenBlazor(config);

            // Menú de navegación lateral (NavMenu).
            services.AddScoped<INavMenuService, MenuServicio>();
            services.RegistrarServiciosBlazorUIWeb();

            // Servicio para obtener la información del usuario autenticado.
            services.AddScoped(sp =>
            {
                AuthenticationStateService authService = sp.GetRequiredService<AuthenticationStateService>();
                authService.ObtenerInformacionUsuario().ConfigureAwait(false);
                return new TrazabilidadDTO()
                {
                    Usuario = authService.Usuario,
                    IdTransaccion = Guid.NewGuid().ToString().ToUpper(),
                };
            });
            return services;
        }

        #endregion
    }
}
