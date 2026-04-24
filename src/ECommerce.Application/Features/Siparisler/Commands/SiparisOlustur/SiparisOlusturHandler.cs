using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using ECommerce.Domain.ValueObjects;
using MediatR;

namespace ECommerce.Application.Features.Siparisler.Commands.SiparisOlustur;

public class SiparisOlusturHandler(IUnitOfWork uow)
    : IRequestHandler<SiparisOlusturKomutu, string>
{
    public async Task<string> Handle(SiparisOlusturKomutu komut, CancellationToken ct)
    {
        var musteri = await uow.Kategoriler.GetByIdAsync(komut.MusteriId, ct);
        // Müşteri repository ayrı eklenebilir, şimdilik basit tutuyoruz

        var adres = new Adres(
            komut.TeslimatAdresi.AdSoyad,
            komut.TeslimatAdresi.Sokak,
            komut.TeslimatAdresi.Sehir,
            komut.TeslimatAdresi.PostaKodu,
            komut.TeslimatAdresi.Ulke
        );

        var siparis = Siparis.Olustur(komut.MusteriId, adres, komut.Notlar);

        await uow.BeginTransactionAsync(ct);
        try
        {
            foreach (var kalemDto in komut.Kalemler)
            {
                var urun = await uow.Urunler.GetByIdAsync(kalemDto.UrunId, ct)
                    ?? throw new BulunamadiException("Ürün", kalemDto.UrunId);

                // Stok düşür (domain kuralını tetikler)
                urun.StokAzalt(kalemDto.Adet);
                await uow.Urunler.UpdateAsync(urun, ct);

                siparis.KalemEkle(urun.Id, urun.Ad, urun.Fiyat, kalemDto.Adet);
            }

            await uow.Siparisler.AddAsync(siparis, ct);
            await uow.SaveChangesAsync(ct);
            await uow.CommitTransactionAsync(ct);
        }
        catch
        {
            await uow.RollbackTransactionAsync(ct);
            throw;
        }

        return siparis.SiparisNo;
    }
}
