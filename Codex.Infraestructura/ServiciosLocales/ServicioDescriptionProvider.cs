namespace CPM.Codex.Infraestructura.ServiciosLocales
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using CPM.Codex.Aplicacion.Contratos;
    using CPM.Codex.Dominio.Modelos;

    /// <summary>
    /// Propósito: Provee descripciones para clases y propiedades usando glosario y fallback.
    /// Fecha de creación: 18/12/2025 16:04:28.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class ServicioDescriptionProvider : IServicioDescriptionProvider
    {
        /// <summary>
        /// gfhf.
        /// </summary>
        private readonly IServicioDescriptionGlossary glossary;

        /// <summary>
        /// ghjhj.
        /// </summary>
        /// <param name="glossary">hhh.</param>
        public ServicioDescriptionProvider(IServicioDescriptionGlossary glossary)
        {
            this.glossary = glossary;
        }

        /// <summary>
        /// Pobla descripciones de clase y propiedad: glosario → fallback.
        /// </summary>
        /// <param name="classes">Listado de clases detectadas.</param>
        /// <param name="useAi">Bandera de IA (por ahora no participa; reservado para siguiente fase).</param>
        /// <returns><see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task PopulateDescriptionsAsync(List<ClassDef> classes, bool useAi)
        {
            foreach (var c in classes)
            {
                var classDesc = await glossary.GetClassDescriptionAsync(c.ClassName);

                if (!string.IsNullOrWhiteSpace(classDesc))
                {
                    c.ClassSummary = classDesc;
                }
                else
                {
                    c.ClassSummary = "Representa una entidad de dominio basada en datos JSON.";
                    await glossary.AddOrUpdateClassDescriptionAsync(c.ClassName, c.ClassSummary);
                }

                foreach (var p in c.Properties)
                {
                    var propDesc = await glossary.GetPropertyDescriptionAsync(c.ClassName, p.Name);

                    if (!string.IsNullOrWhiteSpace(propDesc))
                    {
                        p.Summary = propDesc;
                    }
                    else
                    {
                        p.Summary = $"Campo {p.Name} ({p.Type}).";
                        await glossary.AddOrUpdatePropertyDescriptionAsync(c.ClassName, p.Name, p.Summary);
                    }
                }
            }
        }
    }
}
