using Microsoft.EntityFrameworkCore;
using Moq;
using SBankApi.Application.DTOs;
using SBankApi.Application.Interfaces;
using SBankApi.Application.Services;
using SBankApi.Domain.Entities;
using SBankApi.Domain.Exceptions;
using SBankApi.Infrastructure.Persistence;
using Xunit;

namespace SBankApi.Tests;

public class CuentaServiceTests
{
    // Método auxiliar para crear una base de datos limpia en memoria para cada prueba
    private BankDbContext ObtenerContextoEnMemoria()
    {
        var opciones = new DbContextOptionsBuilder<BankDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Nombre único para que no se mezclen los datos
            .Options;

        return new BankDbContext(opciones);
    }

    // ==========================================
    // PRUEBA 1: VALIDACIÓN DE REGLA DE RETIRO
    // ==========================================
    [Fact]
    public async Task RegistrarTransaccion_DeberiaLanzarBusinessException_CuandoRetiroSuperaElSaldo()
    {
        // 1.(Preparación de datos)
        var context = ObtenerContextoEnMemoria();

        // Creacion de una cuenta de prueba con saldo de $100 dólares
        var cuenta = new Cuenta { Id = 1, NumeroCuenta = "ACC-TEST-111", Saldo = 100 };
        context.Cuentas.Add(cuenta);
        await context.SaveChangesAsync();

        var mockGenerador = new Mock<IGeneradorNumeroCuenta>();
        var service = new CuentaService(context, mockGenerador.Object);

        // 2.  (Ejecución y Verificación)
        // Intentamos retirar $150 (lo cual debe fallar porque solo tenemos $100)
        var excepcion = await Assert.ThrowsAsync<BusinessException>(() =>
            service.RegistrarTransaccionAsync("ACC-TEST-111", "Retiro", 150)
        );

        // Verificamos que el mensaje de error de la excepción sea el correcto
        Assert.Equal("Fondos insuficientes para realizar el retiro.", excepcion.Message);
    }

    // ==========================================
    // PRUEBA 2: REGISTRO CORRECTO DE DEPÓSITO
    // ==========================================
    [Fact]
    public async Task RegistrarTransaccion_DeberiaSumarSaldo_CuandoDepositoEsExitoso()
    {
        // 1.(Preparación de datos)
        var context = ObtenerContextoEnMemoria();

        // Creacion de una cuenta de prueba con saldo inicial de $50 dólares
        var cuenta = new Cuenta { Id = 2, NumeroCuenta = "ACC-TEST-222", Saldo = 50 };
        context.Cuentas.Add(cuenta);
        await context.SaveChangesAsync();

        var mockGenerador = new Mock<IGeneradorNumeroCuenta>();
        var service = new CuentaService(context, mockGenerador.Object);

        // 2. ACT (Ejecutar el depósito de $100)
        var resultado = await service.RegistrarTransaccionAsync("ACC-TEST-222", "Deposito", 100);

        // 3. (Verificar que el saldo ahora sea $150)
        Assert.Equal(150, resultado.SaldoResultante);

        // Verifica que también se haya guardado correctamente en la base de datos simulada
        var cuentaEnDb = await context.Cuentas.FindAsync(2);
        Assert.Equal(150, cuentaEnDb!.Saldo);
    }

    // ==========================================
    // PRUEBA 3: ALGORITMO DEL NÚMERO DE CUENTA
    // ==========================================
    [Fact]
    public void GeneradorNumeroCuenta_DeberiaCumplirConFormatoYUnicidad()
    {
        // 1. (Preparar el generador real)
        var generador = new GeneradorNumeroCuenta();
        string fechaHoy = DateTime.Now.ToString("yyyyMMdd");

        // 2. (Generar dos números de cuenta consecutivos)
        string cuenta1 = generador.Generar();
        string cuenta2 = generador.Generar();

        // 3.  (Validar que cumpla las especificaciones)
        // - Debe empezar con "ACC-"
        Assert.StartsWith("ACC-", cuenta1);

        // - Debe contener la fecha de hoy (el dia de creacion de la cuenta)
        Assert.Contains(fechaHoy, cuenta1);

        // - Debe tener exactamente 17 caracteres de largo (ACC-[4] + YYYYMMDD[8] + -[1] + XXXX[4])
        Assert.Equal(17, cuenta1.Length);

        // - No deben ser idénticos (unicidad)
        Assert.NotEqual(cuenta1, cuenta2);
    }
}