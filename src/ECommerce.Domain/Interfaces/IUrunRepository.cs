using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface IUrunRepository : IRepository<Urun>
{
    Task<Urun?> GetByUrlSlugAsync(string urlSlug, CancellationToken ct = default);
    Task<IReadOnlyList<Urun>> GetByKategoriIdAsync(Guid kategoriId, CancellationToken ct = default);
    Task<IReadOnlyList<Urun>> AraAsync(string aramaMetni, CancellationToken ct = default);
}
