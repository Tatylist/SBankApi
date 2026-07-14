using Microsoft.EntityFrameworkCore;
using SBankApi.Domain.Entities;

namespace SBankApi.Infrastructure.Persistence;

public class BankDbContext : DbContext
{
    public BankDbContext(DbContextOptions<BankDbContext> options) : base(options) { }

    // Tablas 
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Cuenta> Cuentas => Set<Cuenta>();
    public DbSet<Transaccion> Transacciones => Set<Transaccion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Índice único en NumeroCuenta para evitar que existan dos iguales
        modelBuilder.Entity<Cuenta>()
            .HasIndex(c => c.NumeroCuenta)
            .IsUnique();

        // Conversión a double para evitar problemas de redondeo decimal en SQLite
        modelBuilder.Entity<Cuenta>()
            .Property(c => c.Saldo)
            .HasConversion<double>();

        modelBuilder.Entity<Transaccion>()
            .Property(t => t.Monto)
            .HasConversion<double>();

        modelBuilder.Entity<Transaccion>()
            .Property(t => t.SaldoResultante)
            .HasConversion<double>();
    }
}