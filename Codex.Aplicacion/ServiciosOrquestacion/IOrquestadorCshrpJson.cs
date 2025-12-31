namespace CPM.Codex.Aplicacion.ServiciosOrquestacion
{
    using CPM.Codex.Dominio.Features.CsharpToJson;
    using CPM.Codex.Dominio.Modelos.Features.CsharpToJson;
    using CPM.Codex.Dominio.Modelos.Sealed;

    /// <summary>
    /// Propósito: Describa el propósito para esta interfaz.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public interface IOrquestadorCshrpJson
    {
        /// <summary>
        /// asdasdsd.
        /// </summary>
        /// <param name="request">fghfgh.</param>
        /// <returns>fghgfh.</returns>
        GenerateSampleJsonResponse GenerarJsonEjemplo(GenerateSampleJsonRequest request);
    }
}
