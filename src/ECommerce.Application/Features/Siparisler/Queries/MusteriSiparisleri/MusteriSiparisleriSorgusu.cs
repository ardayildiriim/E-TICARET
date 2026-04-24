using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Siparisler.Queries.MusteriSiparisleri;

public record MusteriSiparisleriSorgusu(Guid MusteriId) : IRequest<List<MusteriSiparisOzetiDto>>;

public record MusteriSiparisOzetiDto(
    Guid Id,
    string SiparisNo,
    string Durum,
    decimal ToplamTutar,
    string ParaBirimi,
    DateTime OlusturmaTarihi,
    int KalemSayisi
);

public class MusteriSiparisleriHandler(IUnitOfWork uow)
    : IRequestHandler<MusteriSiparisleriSorgusu, List<MusteriSiparisOzetiDto>>
{
    public async Task<List<MusteriSiparisOzetiDto>> Handle(MusteriSiparisleriSorgusu sorgu, CancellationToken ct)
    {
        var siparisler = await uow.Siparisler.GetByMusteriIdAsync(sorgu.MusteriId, ct);

        return siparisler
            .OrderByDescending(s => s.OlusturmaTarihi)
            .Select(s => new MusteriSiparisOzetiDto(
                s.Id,
                s.SiparisNo,
                s.Durum.ToString(),
                s.ToplamTutar.Tutar,
                s.ToplamTutar.ParaBirimi,
                s.OlusturmaTarihi,
                s.Kalemler.Count
            ))
            .ToList();
    }
}
