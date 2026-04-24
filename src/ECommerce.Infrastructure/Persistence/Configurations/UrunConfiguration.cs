using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class UrunConfiguration : IEntityTypeConfiguration<Urun>
{
    public void Configure(EntityTypeBuilder<Urun> builder)
    {
        builder.ToTable("urunler");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Ad)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(u => u.UrlSlug)
            .IsRequired()
            .HasMaxLength(250);

        builder.HasIndex(u => u.UrlSlug).IsUnique();

        builder.Property(u => u.Aciklama).HasMaxLength(2000);

        // Para value object'i owned entity olarak saklanır (ayrı tablo yok)
        builder.OwnsOne(u => u.Fiyat, para =>
        {
            para.Property(p => p.Tutar)
                .HasColumnName("fiyat")
                .HasPrecision(18, 2)
                .IsRequired();

            para.Property(p => p.ParaBirimi)
                .HasColumnName("para_birimi")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(u => u.StokAdedi).IsRequired();

        builder.Property(u => u.Durum)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasOne(u => u.Kategori)
            .WithMany(k => k.Urunler)
            .HasForeignKey(u => u.KategoriId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
