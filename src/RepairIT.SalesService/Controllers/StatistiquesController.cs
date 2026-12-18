using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared;

namespace RepairIT.SalesService.Controllers;

[ApiController]
[Route("api/statistiques")]
public class StatistiquesController(IStatistiquesService statistiquesService) : ControllerBase
{
    private const string MessagePeriodeInvalide = "La date de début doit être avant la date de fin";

    // GET /api/statistiques/tableau-de-bord
    [HttpGet("tableau-de-bord")]
    public async Task<ActionResult<TableauDeBordDto>> GetTableauDeBord(CancellationToken cancellationToken)
    {
        return Ok(await statistiquesService.GetTableauDeBordAsync(cancellationToken));
    }

    // GET /api/statistiques/chiffre-affaires?du=2026-12-01&au=2026-12-31
    [HttpGet("chiffre-affaires")]
    public async Task<ActionResult<ChiffreAffairesDto>> GetChiffreAffaires(DateOnly? du, DateOnly? au,
        CancellationToken cancellationToken)
    {
        if (du > au)
        {
            return BadRequest(MessagePeriodeInvalide);
        }

        return Ok(await statistiquesService.GetChiffreAffairesAsync(du, au, cancellationToken));
    }

    // GET /api/statistiques/chiffre-affaires/par-mois?annee=2026
    [HttpGet("chiffre-affaires/par-mois")]
    public async Task<ActionResult<IReadOnlyList<ChiffreAffairesMoisDto>>> GetChiffreAffairesParMois(
        [Range(2000, 2100)] int? annee, CancellationToken cancellationToken)
    {
        return Ok(await statistiquesService.GetChiffreAffairesParMoisAsync(annee, cancellationToken));
    }

    // GET /api/statistiques/chiffre-affaires/export?annee=2026
    [HttpGet("chiffre-affaires/export")]
    public async Task<IActionResult> ExportChiffreAffaires([Range(2000, 2100)] int? annee,
        CancellationToken cancellationToken)
    {
        var csv = await statistiquesService.ExportChiffreAffairesParMoisCsvAsync(annee, cancellationToken);
        return FichierCsv(csv, "chiffre-affaires.csv");
    }

    // GET /api/statistiques/top-produits?nombre=5&du=2026-12-01&au=2026-12-31 
    [HttpGet("top-produits")]
    public async Task<ActionResult<IReadOnlyList<TopProduitDto>>> GetTopProduits([Range(1, 50)] int? nombre,
        DateOnly? du, DateOnly? au, CancellationToken cancellationToken)
    {
        if (du > au)
        {
            return BadRequest(MessagePeriodeInvalide);
        }

        return Ok(await statistiquesService.GetTopProduitsAsync(nombre, du, au, cancellationToken));
    }

    // GET /api/statistiques/top-produits/export
    [HttpGet("top-produits/export")]
    public async Task<IActionResult> ExportTopProduits([Range(1, 50)] int? nombre, DateOnly? du, DateOnly? au,
        CancellationToken cancellationToken)
    {
        if (du > au)
        {
            return BadRequest(MessagePeriodeInvalide);
        }

        var csv = await statistiquesService.ExportTopProduitsCsvAsync(nombre, du, au, cancellationToken);
        return FichierCsv(csv, "top-produits.csv");
    }

    // GET /api/statistiques/performance-mois
    [HttpGet("performance-mois")]
    public async Task<ActionResult<PerformanceMoisDto>> GetPerformanceMois(CancellationToken cancellationToken)
    {
        return Ok(await statistiquesService.GetPerformanceMoisAsync(cancellationToken));
    }

    // GET /api/statistiques/vendeurs?nombre=5&du=2026-12-01&au=2026-12-31
    [HttpGet("vendeurs")]
    public async Task<ActionResult<IReadOnlyList<ClassementVendeurDto>>> GetClassementVendeurs(
        [Range(1, 50)] int? nombre, DateOnly? du, DateOnly? au, CancellationToken cancellationToken)
    {
        if (du > au)
        {
            return BadRequest(MessagePeriodeInvalide);
        }

        return Ok(await statistiquesService.GetClassementVendeursAsync(nombre, du, au, cancellationToken));
    }

    // GET /api/statistiques/meilleurs-clients?nombre=5&du=2026-12-01&au=2026-12-31
    [HttpGet("meilleurs-clients")]
    public async Task<ActionResult<IReadOnlyList<MeilleurClientDto>>> GetMeilleursClients(
        [Range(1, 50)] int? nombre, DateOnly? du, DateOnly? au, CancellationToken cancellationToken)
    {
        if (du > au)
        {
            return BadRequest(MessagePeriodeInvalide);
        }

        return Ok(await statistiquesService.GetMeilleursClientsAsync(nombre, du, au, cancellationToken));
    }

    private FileContentResult FichierCsv(string csv, string nomFichier)
    {
        var contenu = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(contenu, "text/csv", nomFichier);
    }
}