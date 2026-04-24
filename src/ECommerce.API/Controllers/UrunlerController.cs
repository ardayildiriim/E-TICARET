using ECommerce.Application.Features.Urunler.Commands.UrunGuncelle;
using ECommerce.Application.Features.Urunler.Commands.UrunOlustur;
using ECommerce.Application.Features.Urunler.Commands.UrunSil;
using ECommerce.Application.Features.Urunler.Queries.UrunDetay;
using ECommerce.Application.Features.Urunler.Queries.UrunListesi;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UrunlerController(IMediator mediator) : ControllerBase
{
    /// <summary>Ürün listesini sayfalı olarak getirir.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? kategoriId,
        [FromQuery] string? aramaMetni,
        [FromQuery] int sayfaNo = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken ct = default)
    {
        var sorgu = new UrunListesiSorgusu(kategoriId, aramaMetni, sayfaNo, sayfaBoyutu);
        var sonuc = await mediator.Send(sorgu, ct);
        return Ok(sonuc);
    }

    /// <summary>Belirtilen Id'ye sahip ürünü getirir.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var sonuc = await mediator.Send(new UrunDetaySorgusu(id), ct);
        return Ok(sonuc);
    }

    /// <summary>Yeni ürün oluşturur.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UrunOlusturKomutu komut, CancellationToken ct)
    {
        var urunId = await mediator.Send(komut, ct);
        return CreatedAtAction(nameof(GetById), new { id = urunId }, new { id = urunId });
    }

    /// <summary>Mevcut ürünü günceller.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UrunGuncelleKomutu komut, CancellationToken ct)
    {
        if (id != komut.Id) return BadRequest("URL Id ile gövdedeki Id eşleşmiyor.");
        await mediator.Send(komut, ct);
        return NoContent();
    }

    /// <summary>Ürünü soft-delete ile siler.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await mediator.Send(new UrunSilKomutu(id), ct);
        return NoContent();
    }
}
