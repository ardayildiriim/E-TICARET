namespace ECommerce.Application.Common.Models;

/// <summary>
/// Tüm handler'lardan dönen tip-güvenli sonuç sarmalayıcısı.
/// </summary>
public class Sonuc<T>
{
    public bool Basarili { get; private init; }
    public T? Veri { get; private init; }
    public string? Hata { get; private init; }
    public IEnumerable<string> DogrulamaHatalari { get; private init; } = [];

    private Sonuc() { }

    public static Sonuc<T> Tamam(T veri) => new() { Basarili = true, Veri = veri };
    public static Sonuc<T> HataIle(string hata) => new() { Basarili = false, Hata = hata };
    public static Sonuc<T> DogrulamaHataIle(IEnumerable<string> hatalar) => new() { Basarili = false, DogrulamaHatalari = hatalar };
}

public class Sonuc
{
    public bool Basarili { get; private init; }
    public string? Hata { get; private init; }

    private Sonuc() { }

    public static Sonuc Tamam() => new() { Basarili = true };
    public static Sonuc HataIle(string hata) => new() { Basarili = false, Hata = hata };
}
