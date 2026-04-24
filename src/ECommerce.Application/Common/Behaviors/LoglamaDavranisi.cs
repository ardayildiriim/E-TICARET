using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace ECommerce.Application.Common.Behaviors;

/// <summary>
/// Her isteğin süresini ölçer; yavaş istekleri (>500ms) uyarı olarak loglar.
/// </summary>
public class LoglamaDavranisi<TIstek, TCevap>(ILogger<LoglamaDavranisi<TIstek, TCevap>> logger)
    : IPipelineBehavior<TIstek, TCevap>
    where TIstek : notnull
{
    private const int YavasSinirMs = 500;

    public async Task<TCevap> Handle(TIstek istek, RequestHandlerDelegate<TCevap> sonraki, CancellationToken ct)
    {
        var istekAdi = typeof(TIstek).Name;
        logger.LogInformation("İstek başladı: {IstekAdi}", istekAdi);

        var sw = Stopwatch.StartNew();
        try
        {
            var cevap = await sonraki();
            sw.Stop();

            if (sw.ElapsedMilliseconds > YavasSinirMs)
                logger.LogWarning("Yavaş istek: {IstekAdi} - {Sure}ms", istekAdi, sw.ElapsedMilliseconds);
            else
                logger.LogInformation("İstek tamamlandı: {IstekAdi} - {Sure}ms", istekAdi, sw.ElapsedMilliseconds);

            return cevap;
        }
        catch (Exception ex)
        {
            sw.Stop();
            logger.LogError(ex, "İstek hatası: {IstekAdi} - {Sure}ms", istekAdi, sw.ElapsedMilliseconds);
            throw;
        }
    }
}
