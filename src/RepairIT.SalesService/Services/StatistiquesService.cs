using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.SalesService.DB;
using RepairIT.Shared;
using System.Linq.Expressions;
using RepairIT.SalesService.Entite;

namespace RepairIT.SalesService.Services;

public sealed class StatistiquesService(
    SalesDbContext context,
    IOptions<StatistiquesOptions> options,
    TimeProvider timeProvider,
    ILogger<StatistiquesService> logger) : IStatistiquesService
{
    private static readonly CultureInfo CultureCsv = CultureInfo.GetCultureInfo("fr-FR");

    private readonly StatistiquesOptions _options = options.Value;

    public async Task<ChiffreAffairesDto> GetChiffreAffairesAsync(DateOnly? du = null, DateOnly? au = null,
        CancellationToken cancellationToken = default)
    {
        var ventes = context.Ventes.AsNoTracking().FiltrerParPeriode(du, au);

        // Requêtes enchaînées : un DbContext n'accepte pas plusieurs requêtes en parallèle
        var total = await ventes.SumAsync(v => v.Montant, cancellationToken);
        var nombre = await ventes.CountAsync(cancellationToken);

        return new ChiffreAffairesDto(du, au, total, nombre, PanierMoyen(total, nombre));
    }

    public async Task<IReadOnlyList<ChiffreAffairesMoisDto>> GetChiffreAffairesParMoisAsync(int? annee = null,
        CancellationToken cancellationToken = default)
    {
        var anneeChoisie = annee ?? timeProvider.GetUtcNow().Year;
        var debut = new DateTime(anneeChoisie, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var fin = debut.AddYears(1);

        var parMois = await context.Ventes
            .AsNoTracking()
            .Where(v => v.DateVente >= debut && v.DateVente < fin)
            .GroupBy(v => v.DateVente.Month)
            .Select(g => new { Mois = g.Key, Total = g.Sum(v => v.Montant), Nombre = g.Count() })
            .ToDictionaryAsync(m => m.Mois, cancellationToken);

        return Enumerable.Range(1, 12)
            .Select(mois => parMois.TryGetValue(mois, out var m)
                ? new ChiffreAffairesMoisDto(anneeChoisie, mois, m.Total, m.Nombre)
                : new ChiffreAffairesMoisDto(anneeChoisie, mois, 0m, 0))
            .ToList();
    }

    public async Task<IReadOnlyList<TopProduitDto>> GetTopProduitsAsync(int? nombre = null, DateOnly? du = null,
        DateOnly? au = null, CancellationToken cancellationToken = default)
    {
        var taille = nombre ?? _options.TopProduitsParDefaut;

        return await context.Ventes
            .AsNoTracking()
            .FiltrerParPeriode(du, au)
            .GroupBy(v => v.OrdinateurId)
            .Select(g => new { OrdinateurId = g.Key, Quantite = g.Sum(v => v.Quantite), Total = g.Sum(v => v.Montant) })
            .OrderByDescending(p => p.Quantite)
            .ThenByDescending(p => p.Total)
            .Take(taille)
            .Select(p => new TopProduitDto(p.OrdinateurId, p.Quantite, p.Total))
            .ToListAsync(cancellationToken);
    }

    public async Task<TableauDeBordDto> GetTableauDeBordAsync(CancellationToken cancellationToken = default)
    {
        var maintenant = timeProvider.GetUtcNow();
        var debutMois = new DateOnly(maintenant.Year, maintenant.Month, 1);

        var total = await GetChiffreAffairesAsync(cancellationToken: cancellationToken);
        var moisEnCours = await GetChiffreAffairesAsync(du: debutMois, cancellationToken: cancellationToken);
        var performanceMois = await GetPerformanceMoisAsync(cancellationToken);
        var classementVendeurs = await GetClassementVendeursAsync(cancellationToken: cancellationToken);
        var meilleursClients = await GetMeilleursClientsAsync(cancellationToken: cancellationToken);
        var topProduits = await GetTopProduitsAsync(cancellationToken: cancellationToken);
        var dernieresVentes = await context.Ventes
            .AsNoTracking()
            .OrderByDescending(v => v.DateVente)
            .Take(_options.NombreDernieresVentes)
            .Select(v => v.ToDto())
            .ToListAsync(cancellationToken);

        logger.LogInformation("Tableau de bord calculé : {Total} € au total, {TotalMois} € ce mois-ci",
            total.Total, moisEnCours.Total);

        return new TableauDeBordDto(total.Total, moisEnCours.Total, moisEnCours.NombreVentes, topProduits,dernieresVentes, performanceMois, classementVendeurs, meilleursClients);
    }

    public async Task<string> ExportChiffreAffairesParMoisCsvAsync(int? annee = null,
        CancellationToken cancellationToken = default)
    {
        var mois = await GetChiffreAffairesParMoisAsync(annee, cancellationToken);
        var lignes = mois.Select(m => string.Join(';', m.Annee, m.Mois, m.NombreVentes, Montant(m.Total)));

        logger.LogInformation("Export CSV du chiffre d'affaires {Annee}", mois[0].Annee);
        return VersCsv("Annee;Mois;NombreVentes;ChiffreAffaires", lignes);
    }

    public async Task<string> ExportTopProduitsCsvAsync(int? nombre = null, DateOnly? du = null, DateOnly? au = null,
        CancellationToken cancellationToken = default)
    {
        var top = await GetTopProduitsAsync(nombre, du, au, cancellationToken);
        var lignes = top.Select((p, index) =>
            string.Join(';', index + 1, p.OrdinateurId, p.QuantiteVendue, Montant(p.ChiffreAffaires)));

        logger.LogInformation("Export CSV du top {Nombre} produits", top.Count);
        return VersCsv("Rang;OrdinateurId;QuantiteVendue;ChiffreAffaires", lignes);
    }

        public async Task<PerformanceMoisDto> GetPerformanceMoisAsync(CancellationToken cancellationToken = default)
    {
        var maintenant = timeProvider.GetUtcNow();
        var debutMois = new DateOnly(maintenant.Year, maintenant.Month, 1);
        var joursDansLeMois = DateTime.DaysInMonth(maintenant.Year, maintenant.Month);
        var joursEcoules = maintenant.Day;

        var mois = await GetChiffreAffairesAsync(du: debutMois, cancellationToken: cancellationToken);

        var objectif = _options.ObjectifMensuel;
        var pourcentage = Math.Round(mois.Total / objectif * 100, 1);
        var projection = Math.Round(mois.Total / joursEcoules * joursDansLeMois, 2);

        return new PerformanceMoisDto(maintenant.Year, maintenant.Month, mois.Total, mois.NombreVentes,
            objectif, pourcentage, projection, projection >= objectif);
    }

    public async Task<IReadOnlyList<ClassementVendeurDto>> GetClassementVendeursAsync(int? nombre = null,
        DateOnly? du = null, DateOnly? au = null, CancellationToken cancellationToken = default)
    {
        var classement = await ClasserParAsync(v => v.UtilisateurId, nombre, du, au, cancellationToken);
        return classement.Select(c => new ClassementVendeurDto(c.Id, c.Nombre, c.Total)).ToList();
    }

    public async Task<IReadOnlyList<MeilleurClientDto>> GetMeilleursClientsAsync(int? nombre = null,
        DateOnly? du = null, DateOnly? au = null, CancellationToken cancellationToken = default)
    {
        var classement = await ClasserParAsync(v => v.ClientId, nombre, du, au, cancellationToken);
        return classement.Select(c => new MeilleurClientDto(c.Id, c.Nombre, c.Total)).ToList();
    }

    private async Task<IReadOnlyList<(int Id, int Nombre, decimal Total)>> ClasserParAsync(
        Expression<Func<Vente, int>> cle, int? nombre, DateOnly? du, DateOnly? au, CancellationToken cancellationToken)
    {
        var classement = await context.Ventes
            .AsNoTracking()
            .FiltrerParPeriode(du, au)
            .GroupBy(cle)
            .Select(g => new { Id = g.Key, Nombre = g.Count(), Total = g.Sum(v => v.Montant) })
            .OrderByDescending(c => c.Total)
            .ThenByDescending(c => c.Nombre)
            .Take(nombre ?? _options.TailleClassementParDefaut)
            .ToListAsync(cancellationToken);

        return classement.Select(c => (c.Id, c.Nombre, c.Total)).ToList();
    }

    private static decimal PanierMoyen(decimal total, int nombre) =>
        nombre == 0 ? 0m : Math.Round(total / nombre, 2);

    private static string Montant(decimal valeur) => valeur.ToString("0.00", CultureCsv);

    private static string VersCsv(string entete, IEnumerable<string> lignes) =>
        string.Join(Environment.NewLine, lignes.Prepend(entete)) + Environment.NewLine;
}