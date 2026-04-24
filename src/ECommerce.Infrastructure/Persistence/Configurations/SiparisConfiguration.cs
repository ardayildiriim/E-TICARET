using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class SiparisConfiguration : IEntityTypeConfiguration<Siparis>
{
    public void Configure(EntityTypeBuilder<Siparis> builder)
    {
        builder.ToTable("siparisler");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.SiparisNo).IsRequired().HasMaxLength(30);
        builder.HasIndex(s => s.SiparisNo).IsUnique();

        builder.Property(s => s.Durum).HasConversion<string>().HasMaxLength(20);
        builder.Property(s => s.OdemeDurumu).HasConversion<string>().HasMaxLength(20);
        builder.Property(s => s.Notlar).HasMaxLength(1000);

        // Adres value object — owned type
        builder.OwnsOne(s => s.TeslimatAdresi, adres =>
        {
            adres.Property(a => a.AdSoyad).HasColumnName("teslimat_ad_soyad").HasMaxLength(100).IsRequired();
            adres.Property(a => a.Sokak).HasColumnName("teslimat_sokak").HasMaxLength(300).IsRequired();
            adres.Property(a => a.Sehir).HasColumnName("teslimat_sehir").HasMaxLength(100).IsRequired();
            adres.Property(a => a.PostaKodu).HasColumnName("teslimat_posta_kodu").HasMaxLength(10).IsRequired();
            adres.Property(a => a.Ulke).HasColumnName("teslimat_ulke").HasMaxLength(100).IsRequired();
        });

        builder.HasMany(s => s.Kalemler)
            .WithOne(k => k.Siparis)
            .HasForeignKey(k => k.SiparisId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class SiparisKalemiConfiguration : IEntityTypeConfiguration<SiparisKalemi>
{
    public void Configure(EntityTypeBuilder<SiparisKalemi> builder)
    {
        builder.ToTable("siparis_kalemleri");

        builder.HasKey(k => k.Id);

        builder.Property(k => k.UrunAdi).IsRequired().HasMaxLength(200);
        builder.Property(k => k.Adet).IsRequired();

        builder.OwnsOne(k => k.BirimFiyat, para =>
        {
            para.Property(p => p.Tutar).HasColumnName("birim_fiyat").HasPrecision(18, 2).IsRequired();
            para.Property(p => p.ParaBirimi).HasColumnName("para_birimi").HasMaxLength(3).IsRequired();
        });
    }
}
