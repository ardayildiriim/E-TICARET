using FluentValidation;
using MediatR;
using ECommerce.Application.Common.Exceptions;

namespace ECommerce.Application.Common.Behaviors;

/// <summary>
/// Her MediatR isteğini otomatik doğrulayan pipeline davranışı.
/// FluentValidation validator'ları varsa çalışır, yoksa isteği geçirir.
/// </summary>
public class DogrulamaDavranisi<TIstek, TCevap>(IEnumerable<IValidator<TIstek>> dogrulayanlar)
    : IPipelineBehavior<TIstek, TCevap>
    where TIstek : notnull
{
    public async Task<TCevap> Handle(TIstek istek, RequestHandlerDelegate<TCevap> sonraki, CancellationToken ct)
    {
        if (!dogrulayanlar.Any()) return await sonraki();

        var baglamlar = dogrulayanlar.Select(v => v.ValidateAsync(new ValidationContext<TIstek>(istek), ct));
        var sonuclar = await Task.WhenAll(baglamlar);

        var hatalar = sonuclar
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .Select(f => f.ErrorMessage)
            .ToList();

        if (hatalar.Count != 0) throw new DogrulamaException(hatalar);

        return await sonraki();
    }
}
