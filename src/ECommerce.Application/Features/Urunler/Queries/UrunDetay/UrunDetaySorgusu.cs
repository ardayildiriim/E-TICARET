using MediatR;

namespace ECommerce.Application.Features.Urunler.Queries.UrunDetay;

public record UrunDetaySorgusu(Guid UrunId) : IRequest<UrunDetayDto?>;

public record UrunDetayDto(
    Guid Id,
    string Ad,
    string? Aciklama,
    string UrlSlug,
    decimal Fiyat,
    string ParaBirimi,
    int StokAdedi,
    string Durum,
    Guid KategoriId,
    string KategoriAdi,
    DateTime OlusturmaTarihi,
    DateTime? GuncellemeTarihi
);
