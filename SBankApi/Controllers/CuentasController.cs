using Microsoft.AspNetCore.Mvc;
using SBankApi.Application.DTOs;
using SBankApi.Application.Interfaces;

namespace SBankApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CuentasController : ControllerBase
{
    private readonly ICuentaService _cuentaService;

    public CuentasController(ICuentaService cuentaService)
    {
        _cuentaService = cuentaService;
    }

    //  Apertura de cuenta de ahorro
    [HttpPost]
    public async Task<IActionResult> CrearCuenta([FromBody] CrearCuentaRequest request)
    {
        var resultado = await _cuentaService.CrearCuentaAsync(request);
        return Created(string.Empty, resultado);
    }

    // Consulta de saldo actual
    [HttpGet("{numeroCuenta}/saldo")]
    public async Task<IActionResult> ObtenerSaldo(string numeroCuenta)
    {
        var saldo = await _cuentaService.ObtenerSaldoAsync(numeroCuenta);
        return Ok(new { numeroCuenta, saldo });
    }

    // Depósitos y Retiros
    [HttpPost("{numeroCuenta}/transacciones")]
    public async Task<IActionResult> RegistrarTransaccion(string numeroCuenta, [FromQuery] string tipo, [FromBody] TransaccionRequest request)
    {
        // El tipo se envía por parámetro de URL (ej: ?tipo=Deposito o ?tipo=Retiro)
        var resultado = await _cuentaService.RegistrarTransaccionAsync(numeroCuenta, tipo, request.Monto);
        return Ok(resultado);
    }

    // Historial de transacciones de una cuenta
    [HttpGet("{numeroCuenta}/historial")]
    public async Task<IActionResult> ObtenerHistorial(string numeroCuenta)
    {
        var historial = await _cuentaService.ObtenerHistorialAsync(numeroCuenta);
        return Ok(historial);
    }
}