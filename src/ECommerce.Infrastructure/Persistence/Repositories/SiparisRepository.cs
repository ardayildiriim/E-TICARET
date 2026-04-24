using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class SiparisRepository(ECommerceDbContext context)
    : GenericRepository<Siparis>(context), ISiparisRepository
{
    public async Task<Siparis?> GetByNoAsync(string siparisNo, CancellationToken ct = default) =>
        await DbSet.FirstOrDefaultAsync(s => s.SiparisNo == siparisNo, ct);

    public async Task<IReadOnlyList<Siparis>> GetByMusteriIdAsync(Guid musteriId, CancellationToken ct = default) =>
        await DbSet.Include(s => s.Kalemler)
            .Where(s => s.MusteriId == musteriId)
            .OrderByDescending(s => s.OlusturmaTarihi)
            .ToListAsync(ct);

    public async Task<Siparis?> GetWithKalemlerAsync(Guid siparisId, CancellationToken ct = default) =>
        await DbSet.Include(s => s.Kalemler)
            .FirstOrDefaultAsync(s => s.Id == siparisId, ct);
}
