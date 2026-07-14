namespace SBankApi.Domain.Entities;

public class Transaccion
{
    public int Id { get; set; }
    public int CuentaId { get; set; }
    public string Tipo { get; set; } = string.Empty; // Guardará "Deposito" o "Retiro"
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public decimal SaldoResultante { get; set; } // Guarda el saldo histórico de la cuenta justo después de esta transacción

    public Cuenta? Cuenta { get; set; }
}