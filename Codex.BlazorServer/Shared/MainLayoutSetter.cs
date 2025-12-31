namespace CPM.Codex.BlazorServer.Shared
{
    using CPM.BlazorUI.Shared.Layouts;
    using Microsoft.AspNetCore.Components;

    /// <summary>
    /// Propósito: Proporciona los métodos para actualizar secciones de interfaz de usuario del layout principal.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public class MainLayoutSetter : ComponentBase
    {
        #region Propiedades

        /// <summary>
        /// Representa la estructura general para las vistas de la aplicación.
        /// </summary>
        [CascadingParameter]
        public MainLayout? Layout { get; set; }

        /// <summary>
        /// Representa un segmento de contenido de la interfaz de usuario, que será renderizado en la sección Header del layout principal.
        /// </summary>
        [Parameter]
        public RenderFragment? HeaderContent { get; set; }

        #endregion

        #region Métodos Protegidos

        /// <summary>
        /// Método invocado cuándo el componente está listo para iniciar, habiendo recibido sus parámetros iniciales 
        /// desde el el componente padre y renderizado el árbol.
        /// </summary>
        protected override void OnInitialized()
        {
            Layout?.SetHeader(HeaderContent!);
            this.Layout!.BodyExpanded = false;
            this.Layout!.BodyStyle = string.Empty;
        }

        #endregion
    }
}
