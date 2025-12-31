namespace CPM.Codex.Infraestructura.ServiciosLocales
{
    using CPM.Codex.Aplicacion.Contratos;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 18/12/2025 15:57:55.
    /// Creador: CAPOME (banr25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    public sealed class ServicioDescriptionGlossaryService : IServicioDescriptionGlossary
    {
        /// <summary>
        /// sdsd.
        /// </summary>
        private readonly IServicioGlossaryStore store;

        /// <summary>
        /// asdsd.
        /// </summary>
        private readonly SemaphoreSlim gate = new(1, 1);

        /// <summary>
        /// asdsd.
        /// </summary>
        /// <param name="store">eee.</param>
        public ServicioDescriptionGlossaryService(IServicioGlossaryStore store) => this.store = store;

        /// <summary>
        /// ldldd.
        /// </summary>
        /// <param name="className">asdsd.</param>
        /// <returns>sdfdfff.</returns>
        public async Task<string?> GetClassDescriptionAsync(string className)
        {
            if (string.IsNullOrWhiteSpace(className))
            {
                return null;
            }

            var data = await store.LoadAsync();

            return data.ClassDescriptions.TryGetValue(className, out var description)
                ? description
                : null;
        }

        /// <summary>
        /// asddd.
        /// </summary>
        /// <param name="className">wfwff.</param>
        /// <param name="description">sddd.</param>
        /// <returns>fffww.</returns>
        public async Task AddOrUpdateClassDescriptionAsync(string className, string description)
        {
            if (string.IsNullOrWhiteSpace(className) || string.IsNullOrWhiteSpace(description))
            {
                return;
            }

            await gate.WaitAsync();
            try
            {
                var data = await store.LoadAsync();
                data.ClassDescriptions[className.Trim()] = description.Trim();
                await store.SaveAsync(data);
            }
            finally
            {
                gate.Release();
            }
        }

        /// <summary>
        /// wwddddd.
        /// </summary>
        /// <param name="className">sdsdsd.</param>
        /// <param name="propertyName">sadsd.</param>
        /// <returns>wdddd.</returns>
        public async Task<string?> GetPropertyDescriptionAsync(
     string className,
     string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                return null;
            }

            var data = await store.LoadAsync();
            var key = BuildPropertyKey(className, propertyName);

            if (!string.IsNullOrWhiteSpace(className) &&
                data.PropertyDescriptions.TryGetValue(key, out var desc))
            {
                return desc;
            }

            return data.GenericPropertyDescriptions.TryGetValue(propertyName, out var genericDesc)
                ? genericDesc
                : null;
        }

        /// <summary>
        /// wwddddd.
        /// </summary>
        /// <param name="className">sdsdsd.</param>
        /// <param name="propertyName">sadsd.</param>
        /// <param name="description">asdsd.</param>
        /// <returns>wdddd.</returns>
        public async Task AddOrUpdatePropertyDescriptionAsync(string className, string propertyName, string description)
        {
            if (string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(description))
            {
                return;
            }

            await gate.WaitAsync();
            try
            {
                var data = await store.LoadAsync();
                var key = BuildPropertyKey(className, propertyName);

                if (!string.IsNullOrWhiteSpace(className))
                {
                    data.PropertyDescriptions[key] = description.Trim();
                }

                data.GenericPropertyDescriptions[propertyName.Trim()] = description.Trim();
                await store.SaveAsync(data);
            }
            finally
            {
                gate.Release();
            }
        }

        /// <summary>
        /// ddds.
        /// </summary>
        /// <returns>eeg.</returns>
        public async Task<IReadOnlyList<KeyValuePair<string, string>>> GetGenericPropertyEntriesAsync()
        {
            var data = await store.LoadAsync();
            return data.GenericPropertyDescriptions.ToList();
        }

        /// <summary>
        /// sdffd.
        /// </summary>
        /// <param name="entries">ghgh.</param>
        /// <returns>fgghh.</returns>
        public async Task ReplaceGenericPropertyEntriesAsync(IEnumerable<(string PropertyName, string Description)> entries)
        {
            await gate.WaitAsync();
            try
            {
                var data = await store.LoadAsync();
                data.GenericPropertyDescriptions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                foreach (var e in entries)
                {
                    if (string.IsNullOrWhiteSpace(e.PropertyName) || string.IsNullOrWhiteSpace(e.Description))
                    {
                        continue;
                    }

                    data.GenericPropertyDescriptions[e.PropertyName.Trim()] = e.Description.Trim();
                }

                await store.SaveAsync(data);
            }
            finally
            {
                gate.Release();
            }
        }

        /// <summary>
        /// asdsd.
        /// </summary>
        /// <returns>eeff.</returns>
        public async Task<IReadOnlyList<KeyValuePair<string, string>>> GetClassEntriesAsync()
        {
            var data = await store.LoadAsync();
            return data.ClassDescriptions.ToList();
        }

        /// <summary>
        /// dfdsff.
        /// </summary>
        /// <param name="entries">dfgfg.</param>
        /// <returns>dfggg.</returns>
        public async Task ReplaceClassEntriesAsync(IEnumerable<(string ClassName, string Description)> entries)
        {
            await gate.WaitAsync();
            try
            {
                var data = await store.LoadAsync();
                data.ClassDescriptions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                foreach (var e in entries)
                {
                    if (string.IsNullOrWhiteSpace(e.ClassName) || string.IsNullOrWhiteSpace(e.Description))
                    {
                        continue;
                    }

                    data.ClassDescriptions[e.ClassName.Trim()] = e.Description.Trim();
                }

                await store.SaveAsync(data);
            }
            finally
            {
                gate.Release();
            }
        }

        /// <summary>
        /// wwddddd.
        /// </summary>
        /// <param name="className">sdsdsd.</param>
        /// <param name="propertyName">sadsd.</param>
        /// <returns>wdddd.</returns>
        private static string BuildPropertyKey(string className, string propertyName) =>
            string.IsNullOrWhiteSpace(className) ? propertyName : $"{className}.{propertyName}";
    }
}
