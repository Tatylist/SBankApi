using Microsoft.AspNetCore.Mvc;
using SBankApi.Application.DTOs;
using SBankApi.Application.Interfaces;

namespace SBankApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpPost]
    public async Task<IActionResult> CrearCliente([FromBody] CrearClienteRequest request)
    {
        var resultado = await _clienteService.CrearClienteAsync(request);
        return Created(string.Empty, resultado);
    }
}