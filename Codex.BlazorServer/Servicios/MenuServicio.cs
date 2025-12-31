namespace CPM.Codex.BlazorServer.Servicios
{
    using CPM.BlazorUI.DTOs;
    using CPM.BlazorUI.Servicios;

    /// <summary>
    /// Propósito: Implementa los métodos necesarios para la administración de menús de la aplicación.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public class MenuServicio : NavMenuService
    {
        #region Constructores

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="MenuServicio"/>.
        /// </summary>
        public MenuServicio()
        {
            MenuDTO[] menus = new MenuDTO[]
            {
                new MenuDTO()
                {
                    Nombre = "Inicio",
                    Titulo = "Inicio",
                    Descripcion = "Página de bienvenida",
                    Nuevo = true,
                    Ruta = string.Empty,
                    Icono = "dashboard",
                },
            };

            this.InicializarListaMenus(menus);
        }

        #endregion
    }
}
