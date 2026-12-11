using GestorIngresosGastos.Data;
using GestorIngresosGastos.Models;
using GestorIngresosGastos.Services;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace test
{
    [TestFixture]
    public class PruebasUnitariasModulos
    {
        private AppDbContext CrearContextoEnMemoria()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: $"FinanzasUnitTest_{Guid.NewGuid()}")
                .Options;

            var context = new AppDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        // ==================== PRUEBA UNITARIA 1: MÓDULO REGISTRO (RF-01) ====================
        [Test]
        public async Task UnitTest01_Registro_DebeRegistrarUsuarioNuevoYRechazarDuplicado()
        {
            using var context = CrearContextoEnMemoria();
            var authService = new AuthService(context);

            var nuevo = new Usuario
            {
                Nombre = "Diego Prueba",
                Correo = "diego.unitario@correo.com",
                Password = "1234"
            };

            bool registrado = await authService.RegistrarUsuarioAsync(nuevo);
            bool duplicado = await authService.RegistrarUsuarioAsync(nuevo);

            Assert.That(registrado, Is.True);
            Assert.That(duplicado, Is.False);
        }

        // ==================== PRUEBA UNITARIA 2: MÓDULO LOGIN (RF-02) ====================
        [Test]
        public async Task UnitTest02_Login_DebeValidarCredencialesCorrectasEIncorrectas()
        {
            using var context = CrearContextoEnMemoria();
            var authService = new AuthService(context);

            var usuarioValido = await authService.ValidarCredencialesAsync("admin@correo.com", "1234");
            var usuarioInvalido = await authService.ValidarCredencialesAsync("admin@correo.com", "clave_mala");

            Assert.That(usuarioValido, Is.Not.Null);
            Assert.That(usuarioValido!.Id, Is.EqualTo(1));
            Assert.That(usuarioInvalido, Is.Null);
        }

        // ==================== PRUEBA UNITARIA 3: MÓDULO DASHBOARD (RF-03) ====================
        [Test]
        public async Task UnitTest03_Dashboard_DebeCalcularBalanceExactoPorUsuario()
        {
            using var context = CrearContextoEnMemoria();
            var dashboardService = new DashboardService(context);

            // Según los datos semilla de AppDbContext para UsuarioId = 1:
            // Ingreso = 35,000 | Gasto = 3,800 -> Balance esperado = 31,200
            var resumen = await dashboardService.ObtenerResumenFinancieroAsync(1);

            Assert.That(resumen.TotalIngresos, Is.EqualTo(35000m));
            Assert.That(resumen.TotalGastos, Is.EqualTo(3800m));
            Assert.That(resumen.BalanceDisponible, Is.EqualTo(31200m));
        }

        // ==================== PRUEBA UNITARIA 4: MÓDULO GASTOS (RF-04) ====================
        [Test]
        public async Task UnitTest04_Gastos_DebeCrearYListarSoloGastosDelUsuario()
        {
            using var context = CrearContextoEnMemoria();
            var gastoService = new GastoService(context);

            var nuevoGasto = new Gasto
            {
                Descripcion = "Supermercado",
                Monto = 4200m,
                TipoGasto = "Variable",
                Categoria = "Alimentación",
                Fecha = DateTime.Now,
                UsuarioId = 1
            };

            await gastoService.CrearAsync(nuevoGasto);
            var lista = await gastoService.ObtenerPorUsuarioAsync(1);

            Assert.That(lista.Count, Is.EqualTo(2));
            Assert.That(lista.Any(g => g.Descripcion == "Supermercado" && g.Monto == 4200m), Is.True);
        }

        // ==================== PRUEBA UNITARIA 5: MÓDULO INGRESOS (RF-05) ====================
        [Test]
        public async Task UnitTest05_Ingresos_DebeCrearYEliminarIngresoCorrectamente()
        {
            using var context = CrearContextoEnMemoria();
            var ingresoService = new IngresoService(context);

            var nuevoIngreso = new Ingreso
            {
                Descripcion = "Bono Proyecto",
                Monto = 10000m,
                TipoIngreso = "Activo",
                Fuente = "Freelance",
                Fecha = DateTime.Now,
                UsuarioId = 1
            };

            await ingresoService.CrearAsync(nuevoIngreso);
            var listaDespuesCrear = await ingresoService.ObtenerPorUsuarioAsync(1);
            Assert.That(listaDespuesCrear.Count, Is.EqualTo(2));

            await ingresoService.EliminarAsync(nuevoIngreso.Id, 1);
            var listaDespuesEliminar = await ingresoService.ObtenerPorUsuarioAsync(1);
            Assert.That(listaDespuesEliminar.Count, Is.EqualTo(1));
        }
    }
}
