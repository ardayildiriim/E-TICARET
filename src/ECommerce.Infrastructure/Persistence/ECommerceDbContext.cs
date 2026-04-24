using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence;

public class ECommerceDbContext(DbContextOptions<ECommerceDbContext> options) : DbContext(options)
{
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisKalemi> SiparisKalemleri => Set<SiparisKalemi>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations klasöründeki tüm IEntityTypeConfiguration sınıflarını otomatik uygular
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ECommerceDbContext).Assembly);

        // Soft-delete global filtresi — SilindiMi=true olan kayıtları sorgudan çıkarır
        modelBuilder.Entity<Urun>().HasQueryFilter(u => !u.SilindiMi);
        modelBuilder.Entity<Kategori>().HasQueryFilter(k => !k.SilindiMi);
        modelBuilder.Entity<Siparis>().HasQueryFilter(s => !s.SilindiMi);
        modelBuilder.Entity<Musteri>().HasQueryFilter(m => !m.SilindiMi);

        base.OnModelCreating(modelBuilder);
    }
}
