using FluentValidation;

namespace ECommerce.Application.Features.Urunler.Commands.UrunOlustur;

public class UrunOlusturValidator : AbstractValidator<UrunOlusturKomutu>
{
    public UrunOlusturValidator()
    {
        RuleFor(x => x.Ad)
            .NotEmpty().WithMessage("Ürün adı boş olamaz.")
            .MaximumLength(200).WithMessage("Ürün adı 200 karakterden uzun olamaz.");

        RuleFor(x => x.UrlSlug)
            .NotEmpty().WithMessage("URL slug boş olamaz.")
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("URL slug sadece küçük harf, rakam ve tire içerebilir.");

        RuleFor(x => x.Fiyat)
            .GreaterThanOrEqualTo(0).WithMessage("Fiyat negatif olamaz.");

        RuleFor(x => x.ParaBirimi)
            .NotEmpty().WithMessage("Para birimi boş olamaz.")
            .Length(3).WithMessage("Para birimi 3 karakter olmalıdır (örn: TRY, USD).");

        RuleFor(x => x.StokAdedi)
            .GreaterThanOrEqualTo(0).WithMessage("Stok adedi negatif olamaz.");

        RuleFor(x => x.KategoriId)
            .NotEmpty().WithMessage("Kategori seçilmelidir.");
    }
}
