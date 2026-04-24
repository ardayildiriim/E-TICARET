namespace ECommerce.Domain.ValueObjects;

/// <summary>
/// Tutar ve para birimi bilgisini bir arada tutan değer nesnesi.
/// Value Object olduğu için referans değil, değer eşitliği kullanır.
/// </summary>
public sealed class Para : IEquatable<Para>
{
    public decimal Tutar { get; }
    public string ParaBirimi { get; }

    private Para() { ParaBirimi = null!; }

    public Para(decimal tutar, string paraBirimi = "TRY")
    {
        if (tutar < 0) throw new ArgumentException("Tutar negatif olamaz.", nameof(tutar));
        if (string.IsNullOrWhiteSpace(paraBirimi)) throw new ArgumentException("Para birimi boş olamaz.", nameof(paraBirimi));

        Tutar = tutar;
        ParaBirimi = paraBirimi.ToUpperInvariant();
    }

    public Para Ekle(Para diger)
    {
        if (ParaBirimi != diger.ParaBirimi)
            throw new InvalidOperationException("Farklı para birimleri toplanamaz.");
        return new Para(Tutar + diger.Tutar, ParaBirimi);
    }

    public Para Carp(int adet) => new(Tutar * adet, ParaBirimi);

    public bool Equals(Para? diger) =>
        diger is not null && Tutar == diger.Tutar && ParaBirimi == diger.ParaBirimi;

    public override bool Equals(object? obj) => Equals(obj as Para);
    public override int GetHashCode() => HashCode.Combine(Tutar, ParaBirimi);
    public override string ToString() => $"{Tutar:F2} {ParaBirimi}";

    public static Para Sifir(string paraBirimi = "TRY") => new(0, paraBirimi);
}
