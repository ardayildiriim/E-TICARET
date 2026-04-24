using ECommerce.Domain.Common;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities;

public class Musteri : BaseEntity
{
    public string Ad { get; private set; } = string.Empty;
    public string Soyad { get; private set; } = string.Empty;
    public string Eposta { get; private set; } = string.Empty;
    public string? Telefon { get; private set; }
    public Adres? TeslimatAdresi { get; private set; }

    public IReadOnlyCollection<Siparis> Siparisler => _siparisler.AsReadOnly();

    private readonly List<Siparis> _siparisler = [];

    private Musteri() { } // EF Core için

    public static Musteri Olustur(string ad, string soyad, string eposta, string? telefon = null)
    {
        return new Musteri
        {
            Ad = ad,
            Soyad = soyad,
            Eposta = eposta.ToLowerInvariant(),
            Telefon = telefon
        };
    }

    public void AdresGuncelle(Adres adres)
    {
        TeslimatAdresi = adres;
        base.Guncelle();
    }

    public void BilgileriGuncelle(string ad, string soyad, string? telefon)
    {
        Ad = ad;
        Soyad = soyad;
        Telefon = telefon;
        base.Guncelle();
    }

    public string TamAd => $"{Ad} {Soyad}";
}
