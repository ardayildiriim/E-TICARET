using MediatR;

namespace ECommerce.Application.Features.Siparisler.Queries.SiparisDetay;

public record SiparisDetaySorgusu(Guid SiparisId) : IRequest<SiparisDetayDto?>;

public record SiparisDetayDto(
    Guid Id,
    string SiparisNo,
    Guid MusteriId,
    string Durum,
    string OdemeDurumu,
    decimal ToplamTutar,
    string ParaBirimi,
    string TeslimatAdresi,
    string? Notlar,
    DateTime OlusturmaTarihi,
    List<SiparisKalemiDto> Kalemler
);

public record SiparisKalemiDto(
    Guid UrunId,
    string UrunAdi,
    int Adet,
    decimal BirimFiyat,
    decimal ToplamFiyat,
    string ParaBirimi
);
