using ECommerce.Application.Common.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Urunler.Commands.UrunSil;

public record UrunSilKomutu(Guid Id) : IRequest;

public class UrunSilHandler(IUnitOfWork uow) : IRequestHandler<UrunSilKomutu>
{
    public async Task Handle(UrunSilKomutu komut, CancellationToken ct)
    {
        var urun = await uow.Urunler.GetByIdAsync(komut.Id, ct)
            ?? throw new BulunamadiException("Ürün", komut.Id);

        await uow.Urunler.DeleteAsync(urun, ct);
        await uow.SaveChangesAsync(ct);
    }
}
