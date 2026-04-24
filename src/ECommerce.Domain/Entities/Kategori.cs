using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Kategori : BaseEntity
{
    public string Ad { get; private set; } = string.Empty;
    public string? Aciklama { get; private set; }
    public string UrlSlug { get; private set; } = string.Empty;
    public Guid? UstKategoriId { get; private set; }

    public Kategori? UstKategori { get; private set; }
    public IReadOnlyCollection<Kategori> AltKategoriler => _altKategoriler.AsReadOnly();
    public IReadOnlyCollection<Urun> Urunler => _urunler.AsReadOnly();

    private readonly List<Kategori> _altKategoriler = [];
    private readonly List<Urun> _urunler = [];

    private Kategori() { } // EF Core için

    public static Kategori Olustur(string ad, string urlSlug, string? aciklama = null, Guid? ustKategoriId = null)
    {
        return new Kategori
        {
            Ad = ad,
            UrlSlug = urlSlug,
            Aciklama = aciklama,
            UstKategoriId = ustKategoriId
        };
    }

    public void Guncelle(string ad, string urlSlug, string? aciklama = null)
    {
        Ad = ad;
        UrlSlug = urlSlug;
        Aciklama = aciklama;
        base.Guncelle();
    }
}
