using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using test.Reporting;

namespace test
{
    [TestFixture]
    public class PruebasModulosTests
    {
        private IWebDriver _driver;
        private WebDriverWait _wait;
        private const string BaseUrl = "https://localhost:7098";

        private static readonly List<ScenarioResult> _resultados = new();
        private static readonly string RutaProyecto = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
        private static readonly string RutaBaseReportes = Path.Combine(RutaProyecto, "TestResults");
        private static readonly string RutaCapturas = Path.Combine(RutaBaseReportes, "screenshots");

        private string _descripcionActual = string.Empty;
        private string _capturaActual = string.Empty;

        [OneTimeSetUp]
        public void IniciarCarpeta()
        {
            Directory.CreateDirectory(RutaCapturas);
        }

        [SetUp]
        public void Setup()
        {
            _capturaActual = string.Empty;
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--ignore-certificate-errors");
            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        [Test, Order(1)]
        public void Test01_ModuloRegistro()
        {
            _descripcionActual = "Registro de un nuevo usuario y redirección al formulario de Login.";
            _driver.Navigate().GoToUrl($"{BaseUrl}/Auth/Register");
            string correoUnico = $"user_{DateTime.Now.Ticks}@correo.com";

            _driver.FindElement(By.Name("Nombre")).SendKeys("Usuario Prueba QA");
            _driver.FindElement(By.Name("Correo")).SendKeys(correoUnico);
            _driver.FindElement(By.Name("Password")).SendKeys("123456");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Espera a que termine el registro y regrese al formulario de Login
            _wait.Until(d => d.FindElement(By.Name("correo")).Displayed);
            Assert.That(_driver.PageSource, Does.Contain("Bienvenido"));
            GuardarCaptura("01_Registro");
        }

        [Test, Order(2)]
        public void Test02_ModuloLogin()
        {
            _descripcionActual = "Inicio de sesión con credenciales válidas y apertura del Dashboard.";
            IniciarSesionAdmin();

            Assert.That(_driver.PageSource, Does.Contain("Resumen Financiero"));
            GuardarCaptura("02_Login");
        }

        [Test, Order(3)]
        public void Test03_ModuloDashboard()
        {
            _descripcionActual = "Visualización de tarjetas KPI (Ingresos, Gastos y Balance Disponible) y tabla de movimientos.";
            IniciarSesionAdmin();

            Assert.That(_driver.PageSource, Does.Contain("Total Ingresos"));
            Assert.That(_driver.PageSource, Does.Contain("Total Gastos"));
            Assert.That(_driver.PageSource, Does.Contain("Balance Disponible"));
            GuardarCaptura("03_Dashboard");
        }

        [Test, Order(4)]
        public void Test04_ModuloGastos()
        {
            _descripcionActual = "Registro y eliminación de un gasto variable en SQLite.";
            IniciarSesionAdmin();

            _driver.Navigate().GoToUrl($"{BaseUrl}/Gastos/Create");
            _driver.FindElement(By.Name("Descripcion")).SendKeys("Gasto Prueba QA");
            _driver.FindElement(By.CssSelector("select[name='TipoGasto'] option[value='Variable']")).Click();
            _driver.FindElement(By.Name("Categoria")).SendKeys("Pruebas");
            _driver.FindElement(By.Name("Monto")).Clear();
            _driver.FindElement(By.Name("Monto")).SendKeys("1500");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            _wait.Until(d => d.PageSource.Contains("Gasto registrado correctamente"));
            Assert.That(_driver.PageSource, Does.Contain("Gasto registrado correctamente"));
            GuardarCaptura("04_Gastos");

            // Limpiar el registro de prueba
            _driver.FindElement(By.CssSelector("form button.btn-danger")).Click();
            _driver.SwitchTo().Alert().Accept();
        }

        [Test, Order(5)]
        public void Test05_ModuloIngresos()
        {
            _descripcionActual = "Validación de monto mayor a cero y registro de un ingreso activo.";
            IniciarSesionAdmin();

            _driver.Navigate().GoToUrl($"{BaseUrl}/Ingresos/Create");
            _driver.FindElement(By.Name("Descripcion")).SendKeys("Ingreso Prueba QA");
            _driver.FindElement(By.Name("Fuente")).SendKeys("QA");
            _driver.FindElement(By.Name("Monto")).Clear();
            _driver.FindElement(By.Name("Monto")).SendKeys("8500");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            _wait.Until(d => d.PageSource.Contains("Ingreso registrado correctamente"));
            Assert.That(_driver.PageSource, Does.Contain("Ingreso registrado correctamente"));
            GuardarCaptura("05_Ingresos");

            // Limpiar el registro de prueba
            _driver.FindElement(By.CssSelector("form button.btn-danger")).Click();
            _driver.SwitchTo().Alert().Accept();
        }

        private void IniciarSesionAdmin()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/Auth/Login");
            _driver.FindElement(By.Name("correo")).SendKeys("admin@correo.com");
            _driver.FindElement(By.Name("password")).SendKeys("1234");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            _wait.Until(d => d.PageSource.Contains("Resumen Financiero"));
        }

        private void GuardarCaptura(string prefijo)
        {
            var screenshot = ((ITakesScreenshot)_driver).GetScreenshot();
            string archivo = $"{prefijo}_{DateTime.Now:HHmmss}.png";
            screenshot.SaveAsFile(Path.Combine(RutaCapturas, archivo));
            _capturaActual = $"screenshots/{archivo}";
        }

        [TearDown]
        public void TearDown()
        {
            bool paso = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Passed;
            if (!paso && _driver != null)
            {
                GuardarCaptura("FAIL_" + TestContext.CurrentContext.Test.Name);
            }

            _resultados.Add(new ScenarioResult
            {
                Name = TestContext.CurrentContext.Test.Name,
                Description = _descripcionActual,
                Passed = paso,
                Message = paso ? "Escenario completado y verificado correctamente." : (TestContext.CurrentContext.Result.Message ?? "Error"),
                ScreenshotRelativePath = _capturaActual
            });

            _driver?.Quit();
            _driver?.Dispose();
        }

        [OneTimeTearDown]
        public void EscribirReporteFinal()
        {
            string rutaHtml = Path.Combine(RutaBaseReportes, "reporte-selenium.html");
            HtmlReportWriter.Generate(rutaHtml, BaseUrl, _resultados);
        }
    }
}

