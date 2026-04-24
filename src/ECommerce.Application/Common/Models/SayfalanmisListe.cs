namespace ECommerce.Application.Common.Models;

/// <summary>
/// Sayfalama bilgisi ile birlikte liste döndürmek için kullanılır.
/// </summary>
public class SayfalanmisListe<T>
{
    public IReadOnlyList<T> Ogeler { get; init; } = [];
    public int ToplamAdet { get; init; }
    public int SayfaNo { get; init; }
    public int SayfaBoyutu { get; init; }
    public int ToplamSayfa => (int)Math.Ceiling(ToplamAdet / (double)SayfaBoyutu);
    public bool OncekiSayfaVar => SayfaNo > 1;
    public bool SonrakiSayfaVar => SayfaNo < ToplamSayfa;
}
