using ECommerce.Domain.Entities;

namespace ECommerce.Domain.Interfaces;

public interface ISiparisRepository : IRepository<Siparis>
{
    Task<Siparis?> GetByNoAsync(string siparisNo, CancellationToken ct = default);
    Task<IReadOnlyList<Siparis>> GetByMusteriIdAsync(Guid musteriId, CancellationToken ct = default);
    Task<Siparis?> GetWithKalemlerAsync(Guid siparisId, CancellationToken ct = default);
}
