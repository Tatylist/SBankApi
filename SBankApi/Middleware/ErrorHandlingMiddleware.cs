using System.Net;
using System.Text.Json;
using SBankApi.Domain.Exceptions;

namespace SBankApi.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError; // Error 500 por defecto
        var mensaje = "Ocurrió un error inesperado en el servidor.";

        // Mapeo de nuestras de excepciones personalizadas  a códigos HTTP 
        if (exception is NotFoundException)
        {
            code = HttpStatusCode.NotFound; // Error 404
            mensaje = exception.Message;
        }
        else if (exception is BusinessException)
        {
            code = HttpStatusCode.BadRequest; // Error 400
            mensaje = exception.Message;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        var resultado = JsonSerializer.Serialize(new { error = mensaje });
        return context.Response.WriteAsync(resultado);
    }
}