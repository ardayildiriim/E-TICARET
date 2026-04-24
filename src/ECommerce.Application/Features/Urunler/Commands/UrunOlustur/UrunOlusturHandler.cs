using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using ECommerce.Domain.ValueObjects;
using MediatR;

namespace ECommerce.Application.Features.Urunler.Commands.UrunOlustur;

public class UrunOlusturHandler(IUnitOfWork uow)
    : IRequestHandler<UrunOlusturKomutu, Guid>
{
    public async Task<Guid> Handle(UrunOlusturKomutu komut, CancellationToken ct)
    {
        var kategoriVar = await uow.Kategoriler.GetByIdAsync(komut.KategoriId, ct);
        if (kategoriVar is null) throw new BulunamadiException("Kategori", komut.KategoriId);

        var slugKullaniliyor = await uow.Urunler.GetByUrlSlugAsync(komut.UrlSlug, ct);
        if (slugKullaniliyor is not null)
            throw new InvalidOperationException($"'{komut.UrlSlug}' URL slug zaten kullanılıyor.");

                    

        var fiyat = new Para(komut.Fiyat, komut.ParaBirimi);
        var urun = Urun.Olustur(komut.Ad, komut.UrlSlug, fiyat, komut.StokAdedi, komut.KategoriId, komut.Aciklama);

        await uow.Urunler.AddAsync(urun, ct);
        await uow.SaveChangesAsync(ct);

        return urun.Id;
    }
}
