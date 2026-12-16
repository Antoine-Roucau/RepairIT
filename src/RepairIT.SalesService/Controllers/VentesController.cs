using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared;

namespace RepairIT.SalesService.Controllers;

// requetes HTTP pour les ventes
[ApiController]
[Route("api/ventes")]
public class VentesController(IVenteService venteService) : ControllerBase
{
    // GET /api/ventes?du=2026-12-01&au=2026-12-31&clientId=1 (filtres facultatifs)
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VenteDto>>> GetHistorique(DateOnly? du, DateOnly? au, int? clientId,
        CancellationToken cancellationToken)
    {
        if (du > au)
        {
            return BadRequest("La date de début doit être avant la date de fin");
        }

        return Ok(await venteService.GetHistoriqueAsync(du, au, clientId, cancellationToken));
    }

    // GET /api/ventes/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<VenteDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var vente = await venteService.GetByIdAsync(id, cancellationToken);
        return vente is null ? NotFound() : Ok(vente);
    }

    // POST /api/ventes
    [HttpPost]
    public async Task<ActionResult<VenteDto>> Create(VenteRequest request, CancellationToken cancellationToken)
    {
        var cree = await venteService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = cree.Id }, cree);
    }
}