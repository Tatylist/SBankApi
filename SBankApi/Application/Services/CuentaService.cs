using Microsoft.EntityFrameworkCore;
using SBankApi.Application.DTOs;
using SBankApi.Application.Interfaces;
using SBankApi.Domain.Entities;
using SBankApi.Domain.Exceptions;
using SBankApi.Infrastructure.Persistence;

namespace SBankApi.Application.Services;

public class CuentaService : ICuentaService
{
    private readonly BankDbContext _context;
    private readonly IGeneradorNumeroCuenta _generador;

    public CuentaService(BankDbContext context, IGeneradorNumeroCuenta generador)
    {
        _context = context;
        _generador = generador;
    }

    public async Task<CuentaDto> CrearCuentaAsync(CrearCuentaRequest request)
    {
        var cliente = await _context.Clientes.FindAsync(request.ClienteId);
        if (cliente == null)
            throw new NotFoundException("El cliente especificado no existe.");

        if (request.SaldoInicial < 0)
            throw new BusinessException("El saldo inicial no puede ser negativo.");

        var cuenta = new Cuenta
        {
            ClienteId = request.ClienteId,
            NumeroCuenta = _generador.Generar(),
            Saldo = request.SaldoInicial
        };

        _context.Cuentas.Add(cuenta);
        await _context.SaveChangesAsync();

        return new CuentaDto(cuenta.NumeroCuenta, cuenta.Saldo);
    }

    public async Task<decimal> ObtenerSaldoAsync(string numeroCuenta)
    {
        var cuenta = await _context.Cuentas
            .FirstOrDefaultAsync(c => c.NumeroCuenta == numeroCuenta);

        if (cuenta == null)
            throw new NotFoundException($"La cuenta {numeroCuenta} no existe.");

        return cuenta.Saldo;
    }

    public async Task<TransaccionDto> RegistrarTransaccionAsync(string numeroCuenta, string tipo, decimal monto)
    {
        if (monto <= 0)
            throw new BusinessException("El monto de la transacción debe ser mayor a cero.");

        var cuenta = await _context.Cuentas
            .FirstOrDefaultAsync(c => c.NumeroCuenta == numeroCuenta);

        if (cuenta == null)
            throw new NotFoundException($"La cuenta {numeroCuenta} no existe.");

        // Validaciones de negocio para Depósitos y Retiros
        if (tipo.Equals("Retiro", StringComparison.OrdinalIgnoreCase))
        {
            if (cuenta.Saldo < monto)
                throw new BusinessException("Fondos insuficientes para realizar el retiro.");

            cuenta.Saldo -= monto;
        }
        else if (tipo.Equals("Deposito", StringComparison.OrdinalIgnoreCase))
        {
            cuenta.Saldo += monto;
        }
        else
        {
            throw new BusinessException("El tipo de transacción debe ser 'Deposito' o 'Retiro'.");
        }

        var transaccion = new Transaccion
        {
            CuentaId = cuenta.Id,
            Tipo = tipo,
            Monto = monto,
            SaldoResultante = cuenta.Saldo
        };

        _context.Transacciones.Add(transaccion);
        await _context.SaveChangesAsync();

        return new TransaccionDto(
            transaccion.Id,
            transaccion.Tipo,
            transaccion.Monto,
            transaccion.Fecha,
            transaccion.SaldoResultante
        );
    }

    public async Task<IEnumerable<TransaccionDto>> ObtenerHistorialAsync(string numeroCuenta)
    {
        var cuenta = await _context.Cuentas
            .Include(c => c.Transacciones)
            .FirstOrDefaultAsync(c => c.NumeroCuenta == numeroCuenta);

        if (cuenta == null)
            throw new NotFoundException($"La cuenta {numeroCuenta} no existe.");

        return cuenta.Transacciones
            .OrderBy(t => t.Fecha)
            .Select(t => new TransaccionDto(
                t.Id,
                t.Tipo,
                t.Monto,
                t.Fecha,
                t.SaldoResultante
            ));
    }
}