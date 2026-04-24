using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class KategoriRepository(ECommerceDbContext context)
    : GenericRepository<Kategori>(context), IKategoriRepository
{
    public async Task<Kategori?> GetByUrlSlugAsync(string urlSlug, CancellationToken ct = default) =>
        await DbSet.FirstOrDefaultAsync(k => k.UrlSlug == urlSlug, ct);

    public async Task<IReadOnlyList<Kategori>> GetUstKategorilerAsync(CancellationToken ct = default) =>
        await DbSet.Where(k => k.UstKategoriId == null).ToListAsync(ct);
}
