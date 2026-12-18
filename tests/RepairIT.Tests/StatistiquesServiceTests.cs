using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using RepairIT.SalesService.DB;
using RepairIT.SalesService.Entite;
using RepairIT.SalesService.Services;

namespace RepairIT.Tests;

public class StatistiquesServiceTests
{
    // date "du jour" fixee pour les tests : 15 novembre 2026 (mois de 30 jours)
    private static readonly DateTimeOffset Maintenant = new(2026, 11, 15, 12, 0, 0, TimeSpan.Zero);

    // BD en memoire differente pour chaque test, date du jour et logger simules avec Moq
    private static (StatistiquesService Service, SalesDbContext Context) CreateService(int topProduitsParDefaut = 5,
        decimal objectifMensuel = 1000m)
    {
        var dbOptions = new DbContextOptionsBuilder<SalesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new SalesDbContext(dbOptions);

        var options = Options.Create(new StatistiquesOptions
        {
            TopProduitsParDefaut = topProduitsParDefaut,
            ObjectifMensuel = objectifMensuel
        });

        var timeProvider = new Mock<TimeProvider>();
        timeProvider.Setup(t => t.GetUtcNow()).Returns(Maintenant);

        var logger = new Mock<ILogger<StatistiquesService>>();
        return (new StatistiquesService(context, options, timeProvider.Object, logger.Object), context);
    }

    private static async Task AddVenteAsync(SalesDbContext context, DateTime dateVente, decimal montant,
        int ordinateurId = 1, int quantite = 1, int utilisateurId = 2, int clientId = 1)
    {
        context.Ventes.Add(new Vente
        {
            DateVente = dateVente,
            Montant = montant,
            OrdinateurId = ordinateurId,
            Quantite = quantite,
            UtilisateurId = utilisateurId,
            ClientId = clientId
        });
        await context.SaveChangesAsync();
    }

    private static DateTime Date(int mois, int jour) => new(2026, mois, jour, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task GetChiffreAffairesAsync_WithVentes_ReturnsTotalCountAndAverageBasket()
    {
        var (service, context) = CreateService();
        await AddVenteAsync(context, Date(10, 1), 100m);
        await AddVenteAsync(context, Date(10, 2), 200m);
        await AddVenteAsync(context, Date(10, 3), 300m);

        var ca = await service.GetChiffreAffairesAsync();

        Assert.Equal(600m, ca.Total);
        Assert.Equal(3, ca.NombreVentes);
        Assert.Equal(200m, ca.PanierMoyen);
    }

    [Fact]
    public async Task GetChiffreAffairesAsync_WithoutVentes_ReturnsZeroWithoutError()
    {
        var (service, _) = CreateService();

        var ca = await service.GetChiffreAffairesAsync();

        // pas de division par zero pour le panier moyen
        Assert.Equal(0m, ca.Total);
        Assert.Equal(0m, ca.PanierMoyen);
    }

    [Fact]
    public async Task GetChiffreAffairesParMoisAsync_ReturnsTwelveMonthsWithZeroForEmptyMonths()
    {
        var (service, context) = CreateService();
        await AddVenteAsync(context, Date(3, 10), 100m);
        await AddVenteAsync(context, Date(3, 20), 50m);
        await AddVenteAsync(context, Date(7, 5), 80m);

        var parMois = await service.GetChiffreAffairesParMoisAsync(2026);

        Assert.Equal(12, parMois.Count);
        Assert.Equal(150m, parMois[2].Total);   // mars
        Assert.Equal(2, parMois[2].NombreVentes);
        Assert.Equal(80m, parMois[6].Total);    // juillet
        Assert.Equal(0m, parMois[0].Total);     // janvier sans vente
    }

    [Fact]
    public async Task GetTopProduitsAsync_OrdersByQuantityAndKeepsRequestedNumber()
    {
        var (service, context) = CreateService();
        await AddVenteAsync(context, Date(10, 1), 500m, ordinateurId: 1, quantite: 1);
        await AddVenteAsync(context, Date(10, 2), 1500m, ordinateurId: 2, quantite: 3);
        await AddVenteAsync(context, Date(10, 3), 1000m, ordinateurId: 3, quantite: 2);

        var top = await service.GetTopProduitsAsync(nombre: 2);

        Assert.Equal(2, top.Count);
        Assert.Equal(2, top[0].OrdinateurId);
        Assert.Equal(3, top[0].QuantiteVendue);
        Assert.Equal(3, top[1].OrdinateurId);
    }

    [Fact]
    public async Task GetTopProduitsAsync_WithoutNumber_UsesConfiguredDefault()
    {
        var (service, context) = CreateService(topProduitsParDefaut: 2);
        for (var ordinateurId = 1; ordinateurId <= 4; ordinateurId++)
        {
            await AddVenteAsync(context, Date(10, ordinateurId), 100m, ordinateurId: ordinateurId);
        }

        var top = await service.GetTopProduitsAsync();

        Assert.Equal(2, top.Count);
    }

    [Fact]
    public async Task GetPerformanceMoisAsync_ComputesPercentageAndProjection()
    {
        var (service, context) = CreateService(objectifMensuel: 1000m);
        await AddVenteAsync(context, Date(11, 3), 100m);
        await AddVenteAsync(context, Date(11, 10), 200m);
        await AddVenteAsync(context, Date(10, 30), 999m);   // mois precedent, non compte

        var performance = await service.GetPerformanceMoisAsync();

        // 300 € en 15 jours sur un mois de 30 jours : 30 % de l'objectif, projection 600 €
        Assert.Equal(300m, performance.ChiffreAffaires);
        Assert.Equal(30m, performance.PourcentageObjectif);
        Assert.Equal(600m, performance.ProjectionFinDeMois);
        Assert.False(performance.ObjectifAtteignable);
    }

    [Fact]
    public async Task GetClassementVendeursAsync_OrdersByTurnover()
    {
        var (service, context) = CreateService();
        await AddVenteAsync(context, Date(10, 1), 100m, utilisateurId: 2);
        await AddVenteAsync(context, Date(10, 2), 100m, utilisateurId: 2);
        await AddVenteAsync(context, Date(10, 3), 900m, utilisateurId: 3);

        var classement = await service.GetClassementVendeursAsync();

        Assert.Equal(3, classement[0].UtilisateurId);
        Assert.Equal(900m, classement[0].ChiffreAffaires);
        Assert.Equal(2, classement[1].NombreVentes);
    }

    [Fact]
    public async Task ExportTopProduitsCsvAsync_ContainsHeaderAndRanksWithFrenchAmounts()
    {
        var (service, context) = CreateService();
        await AddVenteAsync(context, Date(10, 1), 1299.99m, ordinateurId: 1, quantite: 1);
        await AddVenteAsync(context, Date(10, 2), 999.98m, ordinateurId: 5, quantite: 2);

        var lignes = (await service.ExportTopProduitsCsvAsync()).Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal("Rang;OrdinateurId;QuantiteVendue;ChiffreAffaires", lignes[0]);
        Assert.Equal("1;5;2;999,98", lignes[1]);
        Assert.Equal("2;1;1;1299,99", lignes[2]);
    }
}