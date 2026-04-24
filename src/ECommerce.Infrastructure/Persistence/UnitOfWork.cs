using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerce.Infrastructure.Persistence;

public class UnitOfWork(ECommerceDbContext context) : IUnitOfWork
{
    private IDbContextTransaction? _transaction;

    private IUrunRepository? _urunler;
    private ISiparisRepository? _siparisler;
    private IKategoriRepository? _kategoriler;

    public IUrunRepository Urunler => _urunler ??= new UrunRepository(context);
    public ISiparisRepository Siparisler => _siparisler ??= new SiparisRepository(context);
    public IKategoriRepository Kategoriler => _kategoriler ??= new KategoriRepository(context);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default) =>
        _transaction = await context.Database.BeginTransactionAsync(ct);

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is not null)
        {
            await _transaction.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is not null)
        {
            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        context.Dispose();
    }
}
