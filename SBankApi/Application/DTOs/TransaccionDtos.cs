namespace SBankApi.Application.DTOs;

public record TransaccionRequest(
    decimal Monto
);

public record TransaccionDto(
    int Id,
    string Tipo, // "Deposito" o "Retiro"
    decimal Monto,
    DateTime Fecha,
    decimal SaldoResultante
);