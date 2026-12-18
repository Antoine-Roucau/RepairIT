using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RepairIT.SalesService.DB;
using RepairIT.SalesService.Entite;
using RepairIT.SalesService.Services;
using RepairIT.Shared;

namespace RepairIT.Tests;

public class VenteServiceTests
{
    private static readonly DateTime Aujourdhui = DateTime.UtcNow.Date;

    // BD en memoire differente pour chaque test, logger simule avec Moq
    private static (VenteService Service, SalesDbContext Context) CreateService()
    {
        var options = new DbContextOptionsBuilder<SalesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new SalesDbContext(options);
        var logger = new Mock<ILogger<VenteService>>();
        return (new VenteService(context, logger.Object), context);
    }

    // ajoute directement une vente en BD avec une date choisie
    private static async Task AddVenteAsync(SalesDbContext context, DateTime dateVente, int clientId = 1)
    {
        context.Ventes.Add(new Vente { DateVente = dateVente, ClientId = clientId, OrdinateurId = 1, UtilisateurId = 1, Montant = 100m });
        await context.SaveChangesAsync();
    }

    private static DateOnly Jour(DateTime date) => DateOnly.FromDateTime(date);

    [Fact]
    public async Task CreateAsync_NewVente_KeepsRequestDataAndDate()
    {
        var (service, _) = CreateService();

        var cree = await service.CreateAsync(new VenteRequest(ClientId: 2, OrdinateurId: 3, UtilisateurId: 4, Quantite: 2, Montant: 1698m));

        Assert.Equal(2, cree.Quantite);
        Assert.Equal(1698m, cree.Montant);
        Assert.Equal(Aujourdhui, cree.DateVente.Date);
        Assert.NotNull(await service.GetByIdAsync(cree.Id));
    }

    [Fact]
    public async Task GetByIdAsync_UnknownVente_ReturnsNull()
    {
        var (service, _) = CreateService();

        Assert.Null(await service.GetByIdAsync(9999));
    }

    [Fact]
    public async Task GetHistoriqueAsync_WithoutFilter_ReturnsAllFromNewestToOldest()
    {
        var (service, context) = CreateService();
        await AddVenteAsync(context, Aujourdhui.AddDays(-10));
        await AddVenteAsync(context, Aujourdhui.AddDays(-1));
        await AddVenteAsync(context, Aujourdhui.AddDays(-5));

        var historique = await service.GetHistoriqueAsync();

        Assert.Equal(3, historique.Count);
        Assert.Equal(Aujourdhui.AddDays(-1), historique[0].DateVente);
        Assert.Equal(Aujourdhui.AddDays(-10), historique[2].DateVente);
    }

    [Fact]
    public async Task GetHistoriqueAsync_WithDates_KeepsOnlyVentesInPeriodIncludingLastDay()
    {
        var (service, context) = CreateService();
        await AddVenteAsync(context, Aujourdhui.AddDays(-20));
        await AddVenteAsync(context, Aujourdhui.AddDays(-10));
        await AddVenteAsync(context, Aujourdhui.AddDays(-5).AddHours(18));

        // du J-10 au J-5 : la vente de J-5 a 18h doit etre incluse
        var historique = await service.GetHistoriqueAsync(du: Jour(Aujourdhui.AddDays(-10)), au: Jour(Aujourdhui.AddDays(-5)));

        Assert.Equal(2, historique.Count);
    }

    [Fact]
    public async Task GetHistoriqueAsync_WithClient_KeepsOnlyVentesOfThisClient()
    {
        var (service, context) = CreateService();
        await AddVenteAsync(context, Aujourdhui, clientId: 1);
        await AddVenteAsync(context, Aujourdhui, clientId: 2);
        await AddVenteAsync(context, Aujourdhui, clientId: 2);

        var historique = await service.GetHistoriqueAsync(clientId: 2);

        Assert.Equal(2, historique.Count);
        Assert.All(historique, v => Assert.Equal(2, v.ClientId));
    }
}