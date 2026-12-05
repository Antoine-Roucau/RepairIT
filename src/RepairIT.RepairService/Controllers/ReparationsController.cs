using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;
using RepairIT.Shared;

namespace RepairIT.RepairService.Controllers;

// requetes HTTP pour les reparations
[ApiController]
[Route("api/reparations")]
public class ReparationsController(IReparationService reparationService) : ControllerBase
{
    // GET /api/reparations (en cours) ou /api/reparations?archivees=true (archives)
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReparationDto>>> GetAll(CancellationToken cancellationToken, bool archivees = false)
    {
        return Ok(await reparationService.GetAllAsync(archivees, cancellationToken));
    }

    // GET /api/reparations/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReparationDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var reparation = await reparationService.GetByIdAsync(id, cancellationToken);
        return reparation is null ? NotFound() : Ok(reparation);
    }

    // POST /api/reparations (400 si le type de reparation n'existe pas)
    [HttpPost]
    public async Task<ActionResult<ReparationDto>> Create(ReparationRequest request, CancellationToken cancellationToken)
    {
        var cree = await reparationService.CreateAsync(request, cancellationToken);
        if (cree is null)
        {
            return BadRequest($"Le type de réparation {request.TypeReparationId} n'existe pas");
        }

        return CreatedAtAction(nameof(GetById), new { id = cree.Id }, cree);
    }

    // PUT /api/reparations/{id}/cloturer (409 si deja cloturee ou archivee)
    [HttpPut("{id:int}/cloturer")]
    public async Task<IActionResult> Cloturer(int id, CloturerReparationRequest request, CancellationToken cancellationToken)
    {
        return VersReponse(await reparationService.CloturerAsync(id, request, cancellationToken),
            "La réparation est déjà clôturée ou archivée");
    }

    // PUT /api/reparations/{id}/archiver (409 si pas cloturee ou deja archivee)
    [HttpPut("{id:int}/archiver")]
    public async Task<IActionResult> Archiver(int id, CancellationToken cancellationToken)
    {
        return VersReponse(await reparationService.ArchiverAsync(id, cancellationToken),
            "Seule une réparation clôturée et non archivée peut être archivée");
    }

    private IActionResult VersReponse(ResultatOperation resultat, string messageImpossible) => resultat switch
    {
        ResultatOperation.Ok => NoContent(),
        ResultatOperation.Introuvable => NotFound(),
        _ => Conflict(messageImpossible)
    };
}