using SBankApi.Application.DTOs;

namespace SBankApi.Application.Interfaces;

public interface IClienteService
{
    Task<ClienteDto> CrearClienteAsync(CrearClienteRequest request);
}