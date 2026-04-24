using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace ECommerce.Application.Features.Kategoriler.Commands;

public record KategoriOlusturKomutu(
    string Ad,
    string UrlSlug,
    string? Aciklama = null,
    Guid? UstKategoriId = null
) : IRequest<Guid>;

public class KategoriOlusturValidator : AbstractValidator<KategoriOlusturKomutu>
{
    public KategoriOlusturValidator()
    {
        RuleFor(x => x.Ad).NotEmpty().WithMessage("Kategori adı boş olamaz.").MaximumLength(100);
        RuleFor(x => x.UrlSlug).NotEmpty().Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Geçersiz URL slug.");
    }
}

public class KategoriOlusturHandler(IUnitOfWork uow)
    : IRequestHandler<KategoriOlusturKomutu, Guid>
{
    public async Task<Guid> Handle(KategoriOlusturKomutu komut, CancellationToken ct)
    {
        var kategori = Kategori.Olustur(komut.Ad, komut.UrlSlug, komut.Aciklama, komut.UstKategoriId);
        await uow.Kategoriler.AddAsync(kategori, ct);
        await uow.SaveChangesAsync(ct);
        return kategori.Id;
    }
}
