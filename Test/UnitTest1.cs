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
        private IWebDriver _driver = null!;
        private WebDriverWait _wait = null!;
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
            foreach (var archivo in Directory.GetFiles(RutaCapturas))
            {
                try { File.Delete(archivo); } catch { }
            }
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

        // ==================== MÓDULO 1: REGISTRO (RF-01) ====================

        [Test, Order(1)]
        public void Test01_ModuloRegistro_CaminoFeliz()
        {
            _descripcionActual = "Camino Feliz (RF-01): Registro de un nuevo usuario y redirección al formulario de Login.";
            _driver.Navigate().GoToUrl($"{BaseUrl}/Auth/Register");
            string correoUnico = $"user_{DateTime.Now.Ticks}@correo.com";

            _driver.FindElement(By.Name("Nombre")).SendKeys("Usuario Prueba QA");
            _driver.FindElement(By.Name("Correo")).SendKeys(correoUnico);
            _driver.FindElement(By.Name("Password")).SendKeys("1234");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            _wait.Until(d => d.FindElement(By.Name("correo")).Displayed);
            Assert.That(_driver.PageSource, Does.Contain("Bienvenido"));
            GuardarCaptura("01_Registro_CaminoFeliz");
        }

        [Test, Order(2)]
        public void Test02_ModuloRegistro_Negativa_CorreoDuplicado()
        {
            _descripcionActual = "Prueba Negativa (RF-01): Intento de registro con correo ya existente (admin@correo.com) y bloqueo del sistema.";
            _driver.Navigate().GoToUrl($"{BaseUrl}/Auth/Register");

            _driver.FindElement(By.Name("Nombre")).SendKeys("Usuario Duplicado");
            _driver.FindElement(By.Name("Correo")).SendKeys("admin@correo.com");
            _driver.FindElement(By.Name("Password")).SendKeys("1234");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Assert.That(_driver.Url, Does.Contain("/Auth/Register"));
            GuardarCaptura("02_Registro_Negativa");
        }

        [Test, Order(3)]
        public void Test03_ModuloRegistro_Limite_CamposVacios()
        {
            _descripcionActual = "Prueba de Límites (RF-01): Envío del formulario de registro en la frontera mínima (0 caracteres / campos vacíos).";
            _driver.Navigate().GoToUrl($"{BaseUrl}/Auth/Register");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Assert.That(_driver.Url, Does.Contain("/Auth/Register"));
            GuardarCaptura("03_Registro_Limite");
        }

        // ==================== MÓDULO 2: LOGIN (RF-02) ====================

        [Test, Order(4)]
        public void Test04_ModuloLogin_CaminoFeliz()
        {
            _descripcionActual = "Camino Feliz (RF-02): Inicio de sesión con credenciales válidas y apertura del Dashboard.";
            IniciarSesionAdmin();

            Assert.That(_driver.PageSource, Does.Contain("Resumen Financiero"));
            GuardarCaptura("04_Login_CaminoFeliz");
        }

        [Test, Order(5)]
      
        public void Test05_ModuloLogin_Negativa_CredencialesIncorrectas()
        {
            _descripcionActual = "Prueba Negativa (RF-02): Rechazo de acceso ante contraseña incorrecta.";
            _driver.Navigate().GoToUrl($"{BaseUrl}/Auth/Login");
            _driver.FindElement(By.Name("correo")).SendKeys("admin@correo.com");
            _driver.FindElement(By.Name("password")).SendKeys("clave_erronea_999");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Verifica que sigue en la pantalla de Login (ya sea "/" o "/Auth/Login") y no entró al Dashboard
            _wait.Until(d => d.FindElement(By.Name("correo")).Displayed);
            Assert.That(_driver.PageSource, Does.Contain("Bienvenido"));
            Assert.That(_driver.PageSource, Does.Not.Contain("Resumen Financiero"));
            GuardarCaptura("05_Login_Negativa");
        }

        [Test, Order(6)]
        public void Test06_ModuloLogin_Limite_AccesoSinSesion()
        {
            _descripcionActual = "Prueba de Límites / Seguridad (RF-02): Bloqueo de acceso directo por URL a rutas internas (/Gastos) sin sesión activa.";
            _driver.Navigate().GoToUrl($"{BaseUrl}/Gastos/Create");

            // Verifica que al intentar entrar sin sesión te expulsó de vuelta a la pantalla de Login
            _wait.Until(d => d.FindElement(By.Name("correo")).Displayed);
            Assert.That(_driver.PageSource, Does.Contain("Bienvenido"));
            GuardarCaptura("06_Login_Limite_SinSesion");
        }

        // ==================== MÓDULO 3: DASHBOARD (RF-03) ====================

        [Test, Order(7)]
        public void Test07_ModuloDashboard_CaminoFeliz()
        {
            _descripcionActual = "Camino Feliz (RF-03): Visualización de tarjetas KPI (Ingresos, Gastos y Balance Disponible) y tabla de movimientos.";
            IniciarSesionAdmin();

            Assert.That(_driver.PageSource, Does.Contain("Total Ingresos"));
            Assert.That(_driver.PageSource, Does.Contain("Total Gastos"));
            Assert.That(_driver.PageSource, Does.Contain("Balance Disponible"));
            GuardarCaptura("07_Dashboard_CaminoFeliz");
        }

        [Test, Order(8)]
        public void Test08_ModuloDashboard_Negativa_AislamientoDatos()
        {
            _descripcionActual = "Prueba Negativa / Aislamiento (RF-03): Verificación de que una cuenta nueva no visualice movimientos de otros usuarios.";
            string correoAislado = $"aislado_{DateTime.Now.Ticks}@correo.com";
            _driver.Navigate().GoToUrl($"{BaseUrl}/Auth/Register");
            _driver.FindElement(By.Name("Nombre")).SendKeys("Usuario Aislado");
            _driver.FindElement(By.Name("Correo")).SendKeys(correoAislado);
            _driver.FindElement(By.Name("Password")).SendKeys("1234");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            _wait.Until(d => d.FindElement(By.Name("correo")).Displayed);
            IniciarSesion(correoAislado, "1234");

            Assert.That(_driver.PageSource, Does.Not.Contain("Gasto Prueba QA"));
            GuardarCaptura("08_Dashboard_Negativa_Aislamiento");
        }

        [Test, Order(9)]
        public void Test09_ModuloDashboard_Limite_EstadoInicialCero()
        {
            _descripcionActual = "Prueba de Límites (RF-03): Verificación del balance inicial en frontera RD$ 0.00 para una cuenta nueva sin registros.";
            string correoCero = $"cero_{DateTime.Now.Ticks}@correo.com";
            _driver.Navigate().GoToUrl($"{BaseUrl}/Auth/Register");
            _driver.FindElement(By.Name("Nombre")).SendKeys("Usuario Cero");
            _driver.FindElement(By.Name("Correo")).SendKeys(correoCero);
            _driver.FindElement(By.Name("Password")).SendKeys("1234");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            _wait.Until(d => d.FindElement(By.Name("correo")).Displayed);
            IniciarSesion(correoCero, "1234");

            Assert.That(_driver.PageSource, Does.Contain("0.00").Or.Contain("0,00"));
            GuardarCaptura("09_Dashboard_Limite_Cero");
        }

        // ==================== MÓDULO 4: GASTOS (RF-04) ====================

        [Test, Order(10)]
        public void Test10_ModuloGastos_CaminoFeliz()
        {
            _descripcionActual = "Camino Feliz (RF-04): Registro y eliminación de un gasto variable en SQLite.";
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
            GuardarCaptura("10_Gastos_CaminoFeliz");

            _driver.FindElement(By.CssSelector("form button.btn-danger")).Click();
            _driver.SwitchTo().Alert().Accept();
        }

        [Test, Order(11)]
        public void Test11_ModuloGastos_Negativa_MontoNegativo()
        {
            _descripcionActual = "Prueba Negativa (RF-04): Rechazo al intentar registrar un gasto con monto negativo (-500).";
            IniciarSesionAdmin();

            _driver.Navigate().GoToUrl($"{BaseUrl}/Gastos/Create");
            _driver.FindElement(By.Name("Descripcion")).SendKeys("Gasto Negativo QA");
            _driver.FindElement(By.CssSelector("select[name='TipoGasto'] option[value='Variable']")).Click();
            _driver.FindElement(By.Name("Categoria")).SendKeys("Pruebas");
            _driver.FindElement(By.Name("Monto")).Clear();
            _driver.FindElement(By.Name("Monto")).SendKeys("-500");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Assert.That(_driver.Url, Does.Contain("/Gastos/Create"));
            GuardarCaptura("11_Gastos_Negativa");
        }
        [Test, Order(12)]
        public void Test12_ModuloGastos_Limite_MontoCero()
        {
            _descripcionActual = "Prueba de Límites (RF-04): Evaluación de frontera inferior rechazando gasto con monto 0.";
            IniciarSesionAdmin();
            _driver.Navigate().GoToUrl($"{BaseUrl}/Gastos/Create");
            _driver.FindElement(By.Name("Descripcion")).SendKeys("Gasto Frontera Cero");
            _driver.FindElement(By.CssSelector("select[name='TipoGasto'] option[value='Variable']")).Click();
            _driver.FindElement(By.Name("Categoria")).SendKeys("Pruebas");
            _driver.FindElement(By.Name("Monto")).Clear();
            _driver.FindElement(By.Name("Monto")).SendKeys("0");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Assert.That(_driver.Url, Does.Contain("/Gastos/Create"));
            GuardarCaptura("12_Gastos_Limite");
        }
        // ==================== MÓDULO 5: INGRESOS (RF-05) ====================
        [Test, Order(13)]
        public void Test13_ModuloIngresos_CaminoFeliz()
        {
            _descripcionActual = "Camino Feliz (RF-05): Validación de monto mayor a cero y registro de un ingreso activo.";
            IniciarSesionAdmin();
            _driver.Navigate().GoToUrl($"{BaseUrl}/Ingresos/Create");
            _driver.FindElement(By.Name("Descripcion")).SendKeys("Ingreso Prueba QA");
            _driver.FindElement(By.Name("Fuente")).SendKeys("QA");
            _driver.FindElement(By.Name("Monto")).Clear();
            _driver.FindElement(By.Name("Monto")).SendKeys("8500");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            _wait.Until(d => d.PageSource.Contains("Ingreso registrado correctamente"));
            Assert.That(_driver.PageSource, Does.Contain("Ingreso registrado correctamente"));
            GuardarCaptura("13_Ingresos_CaminoFeliz");
            _driver.FindElement(By.CssSelector("form button.btn-danger")).Click();
            _driver.SwitchTo().Alert().Accept();
        }
        [Test, Order(14)]
        public void Test14_ModuloIngresos_Negativa_MontoNegativo()
        {
            _descripcionActual = "Prueba Negativa (RF-05): Rechazo al intentar registrar un ingreso con monto negativo (-100).";
            IniciarSesionAdmin();
            _driver.Navigate().GoToUrl($"{BaseUrl}/Ingresos/Create");
            _driver.FindElement(By.Name("Descripcion")).SendKeys("Ingreso Negativo QA");
            _driver.FindElement(By.Name("Fuente")).SendKeys("QA");
            _driver.FindElement(By.Name("Monto")).Clear();
            _driver.FindElement(By.Name("Monto")).SendKeys("-100");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Assert.That(_driver.Url, Does.Contain("/Ingresos/Create"));
            GuardarCaptura("14_Ingresos_Negativa");
        }
        [Test, Order(15)]
        public void Test15_ModuloIngresos_Limite_MontoCero()
        {
            _descripcionActual = "Prueba de Límites (RF-05): Evaluación de frontera inferior rechazando ingreso con monto 0.";
            IniciarSesionAdmin();
            _driver.Navigate().GoToUrl($"{BaseUrl}/Ingresos/Create");
            _driver.FindElement(By.Name("Descripcion")).SendKeys("Ingreso Frontera Cero");
            _driver.FindElement(By.Name("Fuente")).SendKeys("QA");
            _driver.FindElement(By.Name("Monto")).Clear();
            _driver.FindElement(By.Name("Monto")).SendKeys("0");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Assert.That(_driver.Url, Does.Contain("/Ingresos/Create"));
            GuardarCaptura("15_Ingresos_Limite");
        }
        private void IniciarSesion(string correo, string password)
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/Auth/Login");
            _driver.FindElement(By.Name("correo")).SendKeys(correo);
            _driver.FindElement(By.Name("password")).SendKeys(password);
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            _wait.Until(d => d.PageSource.Contains("Resumen Financiero"));
        }
        private void IniciarSesionAdmin()
        {
            IniciarSesion("admin@correo.com", "1234");
        }
        private void GuardarCaptura(string prefijo)
        {
            var screenshot = ((ITakesScreenshot)_driver).GetScreenshot();
            string archivo = $"{prefijo}{DateTime.Now:HHmmss}.png";
            screenshot.SaveAsFile(Path.Combine(RutaCapturas, archivo));
            _capturaActual = $"screenshots/{archivo}";
        }
        [TearDown]
        public void TearDown()
        {
            bool paso = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Passed;
            if (!paso && _driver != null)
            {
                GuardarCaptura("FAIL" + TestContext.CurrentContext.Test.Name);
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