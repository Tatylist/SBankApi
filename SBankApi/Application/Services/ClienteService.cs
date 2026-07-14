using SBankApi.Application.DTOs;
using SBankApi.Application.Interfaces;
using SBankApi.Domain.Entities;
using SBankApi.Infrastructure.Persistence;

namespace SBankApi.Application.Services;

public class ClienteService : IClienteService
{
    private readonly BankDbContext _context;

    public ClienteService(BankDbContext context)
    {
        _context = context;
    }

    public async Task<ClienteDto> CrearClienteAsync(CrearClienteRequest request)
    {
        var cliente = new Cliente
        {
            NombreCompleto = request.NombreCompleto,
            FechaNacimiento = request.FechaNacimiento,
            Genero = request.Genero,
            IngresoMensual = request.IngresoMensual
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return new ClienteDto(
            cliente.Id,
            cliente.NombreCompleto,
            cliente.FechaNacimiento,
            cliente.Genero,
            cliente.IngresoMensual
        );
    }
}