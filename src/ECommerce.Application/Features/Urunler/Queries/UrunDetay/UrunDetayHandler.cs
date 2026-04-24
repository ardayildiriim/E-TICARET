using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Urunler.Queries.UrunDetay;

public class UrunDetayHandler(IUnitOfWork uow)
    : IRequestHandler<UrunDetaySorgusu, UrunDetayDto?>
{
    public async Task<UrunDetayDto?> Handle(UrunDetaySorgusu sorgu, CancellationToken ct)
    {
        var urun = await uow.Urunler.GetByIdAsync(sorgu.UrunId, ct)
            ?? throw new BulunamadiException("Ürün", sorgu.UrunId);

        return new UrunDetayDto(
            urun.Id,
            urun.Ad,
            urun.Aciklama,
            urun.UrlSlug,
            urun.Fiyat.Tutar,
            urun.Fiyat.ParaBirimi,
            urun.StokAdedi,
            urun.Durum.ToString(),
            urun.KategoriId,
            urun.Kategori?.Ad ?? string.Empty,
            urun.OlusturmaTarihi,
            urun.GuncellemeTarihi
        );
    }
}
