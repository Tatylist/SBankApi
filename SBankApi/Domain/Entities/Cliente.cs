namespace SBankApi.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public string Genero { get; set; } = string.Empty;
    public decimal IngresoMensual { get; set; }

    public ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();
}