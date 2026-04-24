using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Kategoriler.Queries;

public record KategoriListesiSorgusu : IRequest<List<KategoriDto>>;

public record KategoriDto(Guid Id, string Ad, string UrlSlug, string? Aciklama, Guid? UstKategoriId);

public class KategoriListesiHandler(IUnitOfWork uow)
    : IRequestHandler<KategoriListesiSorgusu, List<KategoriDto>>
{
    public async Task<List<KategoriDto>> Handle(KategoriListesiSorgusu sorgu, CancellationToken ct)
    {
        var kategoriler = await uow.Kategoriler.GetAllAsync(ct);
        return kategoriler
            .Where(k => !k.SilindiMi)
            .Select(k => new KategoriDto(k.Id, k.Ad, k.UrlSlug, k.Aciklama, k.UstKategoriId))
            .ToList();
    }
}
