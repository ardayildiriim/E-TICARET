namespace ECommerce.Domain.Interfaces;

/// <summary>
/// Veritabanı işlemlerini atomik olarak yönetir.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IUrunRepository Urunler { get; }
    ISiparisRepository Siparisler { get; }
    IKategoriRepository Kategoriler { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
