namespace SBankApi.Application.DTOs;

public record CrearCuentaRequest(
    int ClienteId,
    decimal SaldoInicial
);

public record CuentaDto(
    string NumeroCuenta,
    decimal Saldo
);