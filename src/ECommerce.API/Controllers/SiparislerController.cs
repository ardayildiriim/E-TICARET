using ECommerce.Application.Features.Siparisler.Commands.SiparisOlustur;
using ECommerce.Application.Features.Siparisler.Queries.MusteriSiparisleri;
using ECommerce.Application.Features.Siparisler.Queries.SiparisDetay;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SiparislerController(IMediator mediator) : ControllerBase
{
    /// <summary>Belirtilen siparişin detayını getirir.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var siparis = await mediator.Send(new SiparisDetaySorgusu(id), ct);
        return Ok(siparis);
    }

    /// <summary>Müşteriye ait tüm siparişleri listeler.</summary>
    [HttpGet("musteri/{musteriId:guid}")]
    public async Task<IActionResult> GetByMusteri(Guid musteriId, CancellationToken ct)
    {
        var siparisler = await mediator.Send(new MusteriSiparisleriSorgusu(musteriId), ct);
        return Ok(siparisler);
    }

    /// <summary>Yeni sipariş oluşturur.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SiparisOlusturKomutu komut, CancellationToken ct)
    {
        var siparisNo = await mediator.Send(komut, ct);
        return CreatedAtAction(nameof(GetById), new { siparisNo }, new { siparisNo });
    }
}
