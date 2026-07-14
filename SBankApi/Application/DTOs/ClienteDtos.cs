namespace SBankApi.Application.DTOs;

public record CrearClienteRequest(
    string NombreCompleto,
    DateTime FechaNacimiento,
    string Genero,
    decimal IngresoMensual
);

public record ClienteDto(
    int Id,
    string NombreCompleto,
    DateTime FechaNacimiento,
    string Genero,
    decimal IngresoMensual
);