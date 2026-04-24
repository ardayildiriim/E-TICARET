using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities;

public class Siparis : BaseEntity
{
    public string SiparisNo { get; private set; } = string.Empty;
    public Guid MusteriId { get; private set; }
    public SiparisDurumu Durum { get; private set; }
    public OdemeDurumu OdemeDurumu { get; private set; }
    public Adres TeslimatAdresi { get; private set; } = null!;
    public string? Notlar { get; private set; }

    public Musteri? Musteri { get; private set; }
    public IReadOnlyCollection<SiparisKalemi> Kalemler => _kalemler.AsReadOnly();

    private readonly List<SiparisKalemi> _kalemler = [];

    public Para ToplamTutar => _kalemler
        .Aggregate(Para.Sifir(), (toplam, kalem) => toplam.Ekle(kalem.ToplamFiyat));

    private Siparis() { } // EF Core için

    public static Siparis Olustur(Guid musteriId, Adres teslimatAdresi, string? notlar = null)
    {
        return new Siparis
        {
            SiparisNo = $"SP{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            MusteriId = musteriId,
            TeslimatAdresi = teslimatAdresi,
            Durum = SiparisDurumu.Beklemede,
            OdemeDurumu = OdemeDurumu.Beklemede,
            Notlar = notlar
        };
    }

    public void KalemEkle(Guid urunId, string urunAdi, Para birimFiyat, int adet)
    {
        var kalem = SiparisKalemi.Olustur(Id, urunId, urunAdi, birimFiyat, adet);
        _kalemler.Add(kalem);
        base.Guncelle();
    }

    public void DurumGuncelle(SiparisDurumu yeniDurum)
    {
        // İptal edilmiş veya iade edilmiş siparişlerin durumu değiştirilemez
        if (Durum is SiparisDurumu.Iptal or SiparisDurumu.IadeEdildi)
            throw new SiparisIslemHatasi($"Sipariş {Durum} durumunda olduğu için güncellenemez.");

        Durum = yeniDurum;
        base.Guncelle();
    }

    public void OdemeAlindi()
    {
        OdemeDurumu = OdemeDurumu.Tamamlandi;
        Durum = SiparisDurumu.Onaylandi;
        base.Guncelle();
    }

    public void Iptal(string? sebep = null)
    {
        if (Durum is SiparisDurumu.Kargolandi or SiparisDurumu.Teslim)
            throw new SiparisIslemHatasi("Kargolanmış veya teslim edilmiş sipariş iptal edilemez.");

        Durum = SiparisDurumu.Iptal;
        if (sebep is not null) Notlar = sebep;
        base.Guncelle();
    }
}
