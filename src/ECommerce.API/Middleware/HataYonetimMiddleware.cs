using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace ECommerce.API.Middleware;

/// <summary>
/// Tüm uygulama hatalarını merkezi olarak yakalar ve tutarlı JSON yanıt döner.
/// </summary>
public class HataYonetimMiddleware(RequestDelegate next, ILogger<HataYonetimMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "İşlenmeyen hata: {Mesaj}", ex.Message);
            await HataYanitDon(context, ex);
        }
    }

    private static async Task HataYanitDon(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, mesaj, hatalar) = exception switch
        {
            BulunamadiException e => (HttpStatusCode.NotFound, e.Message, (IEnumerable<string>?)[]),
            DogrulamaException e => (HttpStatusCode.BadRequest, "Doğrulama hatası", e.Hatalar),
            DomainHatasi e => (HttpStatusCode.BadRequest, e.Message, (IEnumerable<string>?)[]),
            YetkisizErisimException e => (HttpStatusCode.Forbidden, e.Message, (IEnumerable<string>?)[]),
            _ => (HttpStatusCode.InternalServerError, "Sunucu hatası oluştu.", (IEnumerable<string>?)[])
        };

        context.Response.StatusCode = (int)statusCode;

        var yanit = new
        {
            basarili = false,
            mesaj,
            hatalar,
            statusCode = (int)statusCode
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(yanit, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}
