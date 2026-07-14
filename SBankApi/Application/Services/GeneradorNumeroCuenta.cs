namespace SBankApi.Application.Services;

public interface IGeneradorNumeroCuenta
{
    string Generar();
}

public class GeneradorNumeroCuenta : IGeneradorNumeroCuenta
{
    private readonly Random _random = new();

    public string Generar()
    {
        // Formato requerido: ACC-YYYYMMDD-[XXXX] (4 dígitos aleatorios finales)
        string parteFecha = DateTime.Today.ToString("yyyyMMdd");
        int numeroAleatorio = _random.Next(1000, 10000);
        return $"ACC-{parteFecha}-{numeroAleatorio}";
    }
}