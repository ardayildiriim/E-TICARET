using ECommerce.Application.Features.Kategoriler.Commands;
using ECommerce.Application.Features.Kategoriler.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class KategorilerController(IMediator mediator) : ControllerBase
{
    /// <summary>Tüm kategorileri listeler.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var kategoriler = await mediator.Send(new KategoriListesiSorgusu(), ct);
        return Ok(kategoriler);
    }

    /// <summary>Yeni kategori oluşturur.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] KategoriOlusturKomutu komut, CancellationToken ct)
    {
        var id = await mediator.Send(komut, ct);
        return CreatedAtAction(nameof(GetAll), new { id }, new { id });
    }
}
