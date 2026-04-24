using ECommerce.Application.Common.Models;
using MediatR;

namespace ECommerce.Application.Features.Urunler.Queries.UrunListesi;

public record UrunListesiSorgusu(
    Guid? KategoriId = null,
    string? AramaMetni = null,
    int SayfaNo = 1,
    int SayfaBoyutu = 20
) : IRequest<SayfalanmisListe<UrunListesiDto>>;

public record UrunListesiDto(
    Guid Id,
    string Ad,
    string UrlSlug,
    decimal Fiyat,
    string ParaBirimi,
    int StokAdedi,
    string Durum,
    string KategoriAdi
);
