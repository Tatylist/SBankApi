using SBankApi.Application.DTOs;

namespace SBankApi.Application.Interfaces;

public interface ICuentaService
{
    Task<CuentaDto> CrearCuentaAsync(CrearCuentaRequest request);
    Task<decimal> ObtenerSaldoAsync(string numeroCuenta);
    Task<TransaccionDto> RegistrarTransaccionAsync(string numeroCuenta, string tipo, decimal monto);
    Task<IEnumerable<TransaccionDto>> ObtenerHistorialAsync(string numeroCuenta);
}