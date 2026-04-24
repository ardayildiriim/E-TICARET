namespace ECommerce.Domain.Common;

/// <summary>
/// Tüm entity'lerin miras aldığı temel sınıf.
/// Oluşturma ve güncelleme zaman damgaları ile soft-delete desteği içerir.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime OlusturmaTarihi { get; protected set; } = DateTime.UtcNow;
    public DateTime? GuncellemeTarihi { get; protected set; }
    public bool SilindiMi { get; protected set; } = false;

    protected void Guncelle()
    {
        GuncellemeTarihi = DateTime.UtcNow;
    }

    public void Sil()
    {
        SilindiMi = true;
        GuncellemeTarihi = DateTime.UtcNow;
    }
}
