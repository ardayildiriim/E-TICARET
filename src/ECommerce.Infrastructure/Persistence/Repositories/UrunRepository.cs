using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class UrunRepository(ECommerceDbContext context)
    : GenericRepository<Urun>(context), IUrunRepository
{
    public async Task<Urun?> GetByUrlSlugAsync(string urlSlug, CancellationToken ct = default) =>
        await DbSet.Include(u => u.Kategori)
            .FirstOrDefaultAsync(u => u.UrlSlug == urlSlug, ct);

    public async Task<IReadOnlyList<Urun>> GetByKategoriIdAsync(Guid kategoriId, CancellationToken ct = default) =>
        await DbSet.Include(u => u.Kategori)
            .Where(u => u.KategoriId == kategoriId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Urun>> AraAsync(string aramaMetni, CancellationToken ct = default) =>
        await DbSet.Include(u => u.Kategori)
            .Where(u => EF.Functions.ILike(u.Ad, $"%{aramaMetni}%") ||
                        (u.Aciklama != null && EF.Functions.ILike(u.Aciklama, $"%{aramaMetni}%")))
            .ToListAsync(ct);
}
