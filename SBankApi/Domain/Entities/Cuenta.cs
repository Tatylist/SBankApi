namespace SBankApi.Domain.Entities;

public class Cuenta
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string NumeroCuenta { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

 
    public Cliente? Cliente { get; set; }
    public ICollection<Transaccion> Transacciones { get; set; } = new List<Transaccion>();
}