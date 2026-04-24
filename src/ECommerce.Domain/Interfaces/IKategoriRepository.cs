using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface IKategoriRepository : IRepository<Kategori>
{
    Task<Kategori?> GetByUrlSlugAsync(string urlSlug, CancellationToken ct = default);
    Task<IReadOnlyList<Kategori>> GetUstKategorilerAsync(CancellationToken ct = default);
}
