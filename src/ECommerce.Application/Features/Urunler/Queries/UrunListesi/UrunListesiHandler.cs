using ECommerce.Application.Common.Models;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Urunler.Queries.UrunListesi;

public class UrunListesiHandler(IUnitOfWork uow)
    : IRequestHandler<UrunListesiSorgusu, SayfalanmisListe<UrunListesiDto>>
{
    public async Task<SayfalanmisListe<UrunListesiDto>> Handle(UrunListesiSorgusu sorgu, CancellationToken ct)
    {
        var urunler = sorgu.KategoriId.HasValue
            ? await uow.Urunler.GetByKategoriIdAsync(sorgu.KategoriId.Value, ct)
            : string.IsNullOrWhiteSpace(sorgu.AramaMetni)
                ? await uow.Urunler.GetAllAsync(ct)
                : await uow.Urunler.AraAsync(sorgu.AramaMetni, ct);

        var aktifUrunler = urunler.Where(u => !u.SilindiMi).ToList();
        var toplamAdet = aktifUrunler.Count;

        var sayfalanmis = aktifUrunler
            .Skip((sorgu.SayfaNo - 1) * sorgu.SayfaBoyutu)
            .Take(sorgu.SayfaBoyutu)
            .Select(u => new UrunListesiDto(
                u.Id,
                u.Ad,
                u.UrlSlug,
                u.Fiyat.Tutar,
                u.Fiyat.ParaBirimi,
                u.StokAdedi,
                u.Durum.ToString(),
                u.Kategori?.Ad ?? string.Empty
            ))
            .ToList();

        return new SayfalanmisListe<UrunListesiDto>
        {
            Ogeler = sayfalanmis,
            ToplamAdet = toplamAdet,
            SayfaNo = sorgu.SayfaNo,
            SayfaBoyutu = sorgu.SayfaBoyutu
        };
    }
}
