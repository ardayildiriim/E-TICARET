namespace ECommerce.Domain.ValueObjects;

/// <summary>
/// Teslimat ve fatura adresi için değer nesnesi.
/// </summary>
public sealed class Adres : IEquatable<Adres>
{
    public string AdSoyad { get; }
    public string Sokak { get; }
    public string Sehir { get; }
    public string PostaKodu { get; }
    public string Ulke { get; }

    private Adres()
    {
        AdSoyad = null!;
        Sokak = null!;
        Sehir = null!;
        PostaKodu = null!;
        Ulke = null!;
    }

    public Adres(string adSoyad, string sokak, string sehir, string postaKodu, string ulke = "Türkiye")
    {
        AdSoyad = adSoyad;
        Sokak = sokak;
        Sehir = sehir;
        PostaKodu = postaKodu;
        Ulke = ulke;
    }

    public bool Equals(Adres? diger) =>
        diger is not null &&
        AdSoyad == diger.AdSoyad &&
        Sokak == diger.Sokak &&
        Sehir == diger.Sehir &&
        PostaKodu == diger.PostaKodu &&
        Ulke == diger.Ulke;

    public override bool Equals(object? obj) => Equals(obj as Adres);
    public override int GetHashCode() => HashCode.Combine(AdSoyad, Sokak, Sehir, PostaKodu, Ulke);
    public override string ToString() => $"{Sokak}, {Sehir} {PostaKodu}, {Ulke}";
}
