using MediatR;

namespace ECommerce.Application.Features.Urunler.Commands.UrunOlustur;

public record UrunOlusturKomutu(
    string Ad,
    string? Aciklama,
    string UrlSlug,
    decimal Fiyat,
    string ParaBirimi,
    int StokAdedi,
    Guid KategoriId
) : IRequest<Guid>;
