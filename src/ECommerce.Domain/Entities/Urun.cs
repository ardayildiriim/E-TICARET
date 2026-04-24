using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities;

public class Urun : BaseEntity
{
    public string Ad { get; private set; } = string.Empty;
    public string? Aciklama { get; private set; }
    public string UrlSlug { get; private set; } = string.Empty;
    public Para Fiyat { get; private set; } = Para.Sifir();
    public int StokAdedi { get; private set; }
    public UrunDurumu Durum { get; private set; }
    public Guid KategoriId { get; private set; }

    public Kategori? Kategori { get; private set; }

    private Urun() { } // EF Core için

    public static Urun Olustur(string ad, string urlSlug, Para fiyat, int stokAdedi, Guid kategoriId, string? aciklama = null)
    {
        if (stokAdedi < 0) throw new AlanDogrulamaHatasi("Stok adedi negatif olamaz.");

        return new Urun
        {
            Ad = ad,
            UrlSlug = urlSlug,
            Fiyat = fiyat,
            StokAdedi = stokAdedi,
            KategoriId = kategoriId,
            Aciklama = aciklama,
            Durum = stokAdedi > 0 ? UrunDurumu.Aktif : UrunDurumu.StokDisi
        };
    }

    public void FiyatGuncelle(Para yeniFiyat)
    {
        Fiyat = yeniFiyat;
        base.Guncelle();
    }

    public void StokAzalt(int adet)
    {
        if (adet <= 0) throw new AlanDogrulamaHatasi("Azaltılacak adet pozitif olmalıdır.");
        if (StokAdedi < adet) throw new YetersizStokHatasi(Id, adet, StokAdedi);

        StokAdedi -= adet;
        if (StokAdedi == 0) Durum = UrunDurumu.StokDisi;
        base.Guncelle();
    }

    public void StokArttir(int adet)
    {
        if (adet <= 0) throw new AlanDogrulamaHatasi("Artırılacak adet pozitif olmalıdır.");
        StokAdedi += adet;
        if (Durum == UrunDurumu.StokDisi) Durum = UrunDurumu.Aktif;
        base.Guncelle();
    }

    public void Guncelle(string ad, string urlSlug, Para fiyat, int stokAdedi, Guid kategoriId, string? aciklama = null)
    {
        Ad = ad;
        UrlSlug = urlSlug;
        Fiyat = fiyat;
        StokAdedi = stokAdedi;
        KategoriId = kategoriId;
        Aciklama = aciklama;
        base.Guncelle();
    }
}
