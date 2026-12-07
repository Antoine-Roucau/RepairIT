using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;
using RepairIT.Shared;

namespace RepairIT.RepairService.Controllers;

// requetes HTTP pour les types de reparation (liste pour choisir le type a l'enregistrement)
[ApiController]
[Route("api/types-reparation")]
public class TypesReparationController(IReparationService reparationService) : ControllerBase
{
    // GET /api/types-reparation
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TypeReparationDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await reparationService.GetTypesAsync(cancellationToken));
    }
}