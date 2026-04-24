using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Interfaces;
using ECommerce.Domain.ValueObjects;
using MediatR;

namespace ECommerce.Application.Features.Urunler.Commands.UrunGuncelle;

public class UrunGuncelleHandler(IUnitOfWork uow)
    : IRequestHandler<UrunGuncelleKomutu>
{
    public async Task Handle(UrunGuncelleKomutu komut, CancellationToken ct)
    {
        var urun = await uow.Urunler.GetByIdAsync(komut.Id, ct)
            ?? throw new BulunamadiException("Ürün", komut.Id);

        var fiyat = new Para(komut.Fiyat, komut.ParaBirimi);
        urun.Guncelle(komut.Ad, komut.UrlSlug, fiyat, komut.StokAdedi, komut.KategoriId, komut.Aciklama);

        await uow.Urunler.UpdateAsync(urun, ct);
        await uow.SaveChangesAsync(ct);
    }
}
