# SBankApi - Prueba Técnica: Programador Backend

repositorio de **SBankApi**

---

## 🚀 Ficha Técnica del Proyecto

* **Framework Principal:** .NET 10.0 (SDK Preview)
* **Arquitectura:** Arquitectura Limpia (Clean Architecture) / N-Tier
* **Base de Datos:** SQLite con inicialización automática
* **Motor de Pruebas:** xUnit con aserciones fluidas

---

## Estructura del Proyecto (Clean Architecture)

El proyecto está rigurosamente dividido siguiendo las mejores prácticas de separación de responsabilidades:

* **`SBankApi.Domain`**: Contiene las entidades de negocio esenciales (`Cliente`, `Cuenta`, `Transaccion`) y las excepciones personalizadas del dominio (`BusinessException`, `NotFoundException`). Es totalmente pura y no tiene dependencias externas.
* **`SBankApi.Application`**: Alberga las interfaces, la lógica de negocio centralizada (`CuentaService`, `ClienteService`), las reglas de validación financiera (depósitos, retiros) y los DTOs estructurados mediante `record`.
* **`SBankApi.Infrastructure`**: Implementa el acceso a datos mediante Entity Framework Core, administrando el `BankDbContext` y las configuraciones de SQLite.
* **`SBankApi.Controllers` (API Principal)**: La capa de presentación expone los Endpoints REST mapeando los resultados mediante buenas prácticas HTTP. Configura el `ErrorHandlingMiddleware` para capturar excepciones globales de forma segura.
* **`SBankApi.Tests`**: Proyecto dedicado a las pruebas unitarias que validan la lógica de negocio del servicio bancario de manera aislada y controlada.

---

##  Requisitos Previos

Para ejecutar y compilar este proyecto de forma local, tienes que tener instalado:

1. [SDK de .NET 10.0](https://dotnet.microsoft.com/download/dotnet/10.0) o superior.
2. Un entorno de desarrollo como **Visual Studio 2022** (actualizado), **Visual Studio Code**, o a través de la interfaz de comandos (**CLI de .NET**).

---

## Instrucciones de Ejecución y Pruebas

pasos para levantar el entorno:

### 1. Clonar el repositorio
```bash
git clone <https://github.com/Tatylist/SBankApi.git>
cd PruebaBanca
