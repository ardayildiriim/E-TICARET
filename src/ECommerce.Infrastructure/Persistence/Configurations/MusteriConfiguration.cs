using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class MusteriConfiguration : IEntityTypeConfiguration<Musteri>
{
    public void Configure(EntityTypeBuilder<Musteri> builder)
    {
        builder.ToTable("musteriler");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Ad).IsRequired().HasMaxLength(100);
        builder.Property(m => m.Soyad).IsRequired().HasMaxLength(100);
        builder.Property(m => m.Eposta).IsRequired().HasMaxLength(256);
        builder.HasIndex(m => m.Eposta).IsUnique();
        builder.Property(m => m.Telefon).HasMaxLength(20);

        builder.OwnsOne(m => m.TeslimatAdresi, adres =>
        {
            adres.Property(a => a.AdSoyad).HasColumnName("adres_ad_soyad").HasMaxLength(100);
            adres.Property(a => a.Sokak).HasColumnName("adres_sokak").HasMaxLength(300);
            adres.Property(a => a.Sehir).HasColumnName("adres_sehir").HasMaxLength(100);
            adres.Property(a => a.PostaKodu).HasColumnName("adres_posta_kodu").HasMaxLength(10);
            adres.Property(a => a.Ulke).HasColumnName("adres_ulke").HasMaxLength(100);
        });

        builder.HasMany(m => m.Siparisler)
            .WithOne(s => s.Musteri)
            .HasForeignKey(s => s.MusteriId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
