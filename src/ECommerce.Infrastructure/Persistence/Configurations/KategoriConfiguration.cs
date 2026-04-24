using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class KategoriConfiguration : IEntityTypeConfiguration<Kategori>
{
    public void Configure(EntityTypeBuilder<Kategori> builder)
    {
        builder.ToTable("kategoriler");

        builder.HasKey(k => k.Id);

        builder.Property(k => k.Ad).IsRequired().HasMaxLength(100);
        builder.Property(k => k.UrlSlug).IsRequired().HasMaxLength(150);
        builder.HasIndex(k => k.UrlSlug).IsUnique();
        builder.Property(k => k.Aciklama).HasMaxLength(500);

        // Öz referanslı ilişki (üst/alt kategori)
        builder.HasOne(k => k.UstKategori)
            .WithMany(k => k.AltKategoriler)
            .HasForeignKey(k => k.UstKategoriId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);
    }
}
