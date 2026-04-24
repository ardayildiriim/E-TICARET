using FluentValidation;
using MediatR;

namespace ECommerce.Application.Features.Urunler.Commands.UrunGuncelle;

public record UrunGuncelleKomutu(
    Guid Id,
    string Ad,
    string? Aciklama,
    string UrlSlug,
    decimal Fiyat,
    string ParaBirimi,
    int StokAdedi,
    Guid KategoriId
) : IRequest;

public class UrunGuncelleValidator : AbstractValidator<UrunGuncelleKomutu>
{
    public UrunGuncelleValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Ürün Id boş olamaz.");
        RuleFor(x => x.Ad).NotEmpty().WithMessage("Ürün adı boş olamaz.").MaximumLength(200);
        RuleFor(x => x.UrlSlug).NotEmpty().Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Geçersiz URL slug.");
        RuleFor(x => x.Fiyat).GreaterThanOrEqualTo(0).WithMessage("Fiyat negatif olamaz.");
        RuleFor(x => x.StokAdedi).GreaterThanOrEqualTo(0).WithMessage("Stok adedi negatif olamaz.");
        RuleFor(x => x.KategoriId).NotEmpty().WithMessage("Kategori seçilmelidir.");
    }
}
