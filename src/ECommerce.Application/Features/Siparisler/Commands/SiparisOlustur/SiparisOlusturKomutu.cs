using FluentValidation;
using MediatR;

namespace ECommerce.Application.Features.Siparisler.Commands.SiparisOlustur;

public record SiparisOlusturKomutu(
    Guid MusteriId,
    SiparisAdresDto TeslimatAdresi,
    List<SiparisKalemDto> Kalemler,
    string? Notlar = null
) : IRequest<string>;

public record SiparisAdresDto(
    string AdSoyad,
    string Sokak,
    string Sehir,
    string PostaKodu,
    string Ulke = "Türkiye"
);

public record SiparisKalemDto(Guid UrunId, int Adet);

public class SiparisOlusturValidator : AbstractValidator<SiparisOlusturKomutu>
{
    public SiparisOlusturValidator()
    {
        RuleFor(x => x.MusteriId).NotEmpty().WithMessage("Müşteri seçilmelidir.");

        RuleFor(x => x.TeslimatAdresi).NotNull().WithMessage("Teslimat adresi zorunludur.");
        RuleFor(x => x.TeslimatAdresi.AdSoyad).NotEmpty().WithMessage("Ad soyad zorunludur.");
        RuleFor(x => x.TeslimatAdresi.Sehir).NotEmpty().WithMessage("Şehir zorunludur.");
        RuleFor(x => x.TeslimatAdresi.PostaKodu).NotEmpty().WithMessage("Posta kodu zorunludur.");

        RuleFor(x => x.Kalemler)
            .NotEmpty().WithMessage("Sipariş en az bir kalem içermelidir.");

        RuleForEach(x => x.Kalemler).ChildRules(kalem =>
        {
            kalem.RuleFor(k => k.UrunId).NotEmpty().WithMessage("Ürün seçilmelidir.");
            kalem.RuleFor(k => k.Adet).GreaterThan(0).WithMessage("Adet pozitif olmalıdır.");
        });
    }
}
