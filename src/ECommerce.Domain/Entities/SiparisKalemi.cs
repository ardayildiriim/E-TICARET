using ECommerce.Domain.Common;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities;

public class SiparisKalemi : BaseEntity
{
    public Guid SiparisId { get; private set; }
    public Guid UrunId { get; private set; }
    public string UrunAdi { get; private set; } = string.Empty; // Sipariş anındaki adı saklıyoruz
    public Para BirimFiyat { get; private set; } = Para.Sifir();
    public int Adet { get; private set; }

    public Siparis? Siparis { get; private set; }
    public Urun? Urun { get; private set; }

    public Para ToplamFiyat => BirimFiyat.Carp(Adet);

    private SiparisKalemi() { } // EF Core için

    public static SiparisKalemi Olustur(Guid siparisId, Guid urunId, string urunAdi, Para birimFiyat, int adet)
    {
        if (adet <= 0) throw new ArgumentException("Adet pozitif olmalıdır.", nameof(adet));

        return new SiparisKalemi
        {
            SiparisId = siparisId,
            UrunId = urunId,
            UrunAdi = urunAdi,
            BirimFiyat = birimFiyat,
            Adet = adet
        };
    }
}
