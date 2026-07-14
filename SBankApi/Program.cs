using Microsoft.EntityFrameworkCore;
using SBankApi.Application.Interfaces;
using SBankApi.Application.Services;
using SBankApi.Infrastructure.Persistence;
using SBankApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar Controladores al contenedor de servicios
builder.Services.AddControllers();

// 2. Configurar Swagger/OpenAPI para documentar y probar el API fácilmente
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Configurar SQLite como base de datos física
builder.Services.AddDbContext<BankDbContext>(options =>
    options.UseSqlite("Data Source=sbank.db"));

// 4. Inyección de Dependencias (Registrar nuestros servicios personalizados)
builder.Services.AddScoped<IGeneradorNumeroCuenta, GeneradorNumeroCuenta>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<ICuentaService, CuentaService>();

var app = builder.Build();

// 5. Asegurar que la base de datos se cree automáticamente al iniciar si no existe
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BankDbContext>();
    dbContext.Database.EnsureCreated();
}

// 6. Activar la interfaz de Swagger en entorno de desarrollo para probar la API
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 7. Registrar nuestro middleware global para el manejo limpio de excepciones
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();

// 8. Mapear los endpoints de los controladores
app.MapControllers();

app.Run();