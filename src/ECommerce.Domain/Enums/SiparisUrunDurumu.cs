namespace ECommerce.Domain.Enums;

public enum SiparisDurumu
{
    Beklemede = 0,
    Onaylandi = 1,
    Hazirlaniyor = 2,
    Kargolandi = 3,
    Teslim = 4,
    Iptal = 5,
    IadeEdildi = 6
}

public enum OdemeDurumu
{
    Beklemede = 0,
    Tamamlandi = 1,
    Basarisiz = 2,
    IadeEdildi = 3
}

public enum UrunDurumu
{
    Aktif = 0,
    Pasif = 1,
    StokDisi = 2
}
