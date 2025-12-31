namespace CPM.Codex.PruebasIntegracion.ServiciosExternos
{
    using NUnit.Framework;

    /// <summary>
    /// Propósito: Describa el propósito para esta clase.
    /// Fecha de creación: 15/12/2025.
    /// Creador: Ronaldo Barrientos Negrete (BANR25734).
    /// Modificó:
    /// Dependencias de conexiones e interfaces: No Aplica.
    /// </summary>
    [TestFixture]
    [Category(nameof(TestServicio))]
    public class TestServicio
    {
        #region Constructores

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="TestServicio"/>.
        /// </summary>
        public TestServicio()
        {
        }

        #endregion

        #region Métodos Públicos

        /// <summary>
        /// Caso de prueba.
        /// </summary>
        /// <returns>Representa una operación asincrona.</returns>
        [Test]
        public async Task TestMethod()
        {
            await Task.Delay(TimeSpan.FromSeconds(2));
            Assert.That(true);
        }

        #endregion
    }
}
