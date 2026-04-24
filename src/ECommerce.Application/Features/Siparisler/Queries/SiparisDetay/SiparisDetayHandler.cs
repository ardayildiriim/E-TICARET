using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Siparisler.Queries.SiparisDetay;

public class SiparisDetayHandler(IUnitOfWork uow)
    : IRequestHandler<SiparisDetaySorgusu, SiparisDetayDto?>
{
    public async Task<SiparisDetayDto?> Handle(SiparisDetaySorgusu sorgu, CancellationToken ct)
    {
        var siparis = await uow.Siparisler.GetWithKalemlerAsync(sorgu.SiparisId, ct)
            ?? throw new BulunamadiException("Sipariş", sorgu.SiparisId);

        return new SiparisDetayDto(
            siparis.Id,
            siparis.SiparisNo,
            siparis.MusteriId,
            siparis.Durum.ToString(),
            siparis.OdemeDurumu.ToString(),
            siparis.ToplamTutar.Tutar,
            siparis.ToplamTutar.ParaBirimi,
            siparis.TeslimatAdresi.ToString(),
            siparis.Notlar,
            siparis.OlusturmaTarihi,
            siparis.Kalemler.Select(k => new SiparisKalemiDto(
                k.UrunId,
                k.UrunAdi,
                k.Adet,
                k.BirimFiyat.Tutar,
                k.ToplamFiyat.Tutar,
                k.BirimFiyat.ParaBirimi
            )).ToList()
        );
    }
}
