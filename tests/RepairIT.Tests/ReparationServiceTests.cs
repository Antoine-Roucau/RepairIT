using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RepairIT.RepairService.DB;
using RepairIT.RepairService.Entite;
using RepairIT.RepairService.Services;
using RepairIT.Shared;

namespace RepairIT.Tests;

public class ReparationServiceTests
{
    private const int TypeDiagnosticId = 1;

    // BD en memoire differente pour chaque test, avec un type de reparation, logger simule avec Moq
    private static ReparationService CreateService()
    {
        var options = new DbContextOptionsBuilder<RepairDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new RepairDbContext(options);
        context.TypesReparation.Add(new TypeReparation { Id = TypeDiagnosticId, Libelle = "Diagnostic" });
        context.SaveChanges();

        var logger = new Mock<ILogger<ReparationService>>();
        return new ReparationService(context, logger.Object);
    }

    private static ReparationRequest CreateRequest(int typeId = TypeDiagnosticId) =>
        new(ClientId: 1, OrdinateurId: 1, UtilisateurId: 1, TypeReparationId: typeId, Description: "Ne s'allume plus");

    // enregistre puis cloture une reparation, renvoie son id
    private static async Task<int> CreateClosedAsync(ReparationService service)
    {
        var cree = await service.CreateAsync(CreateRequest());
        await service.CloturerAsync(cree!.Id, new CloturerReparationRequest(80m));
        return cree.Id;
    }

    [Fact]
    public async Task CreateAsync_NewReparation_IsWaitingAndNotClosed()
    {
        var service = CreateService();

        var cree = await service.CreateAsync(CreateRequest());

        Assert.NotNull(cree);
        Assert.Equal(StatutReparation.EnAttente, cree.Statut);
        Assert.Null(cree.DateCloture);
        Assert.Equal("Diagnostic", cree.TypeReparation);
    }

    [Fact]
    public async Task CreateAsync_UnknownType_ReturnsNull()
    {
        var service = CreateService();

        Assert.Null(await service.CreateAsync(CreateRequest(typeId: 9999)));
    }

    [Fact]
    public async Task CloturerAsync_OpenReparation_SetsStatusDateAndAmount()
    {
        var service = CreateService();
        var cree = await service.CreateAsync(CreateRequest());

        var resultat = await service.CloturerAsync(cree!.Id, new CloturerReparationRequest(80m));

        var cloturee = await service.GetByIdAsync(cree.Id);
        Assert.Equal(ResultatOperation.Ok, resultat);
        Assert.Equal(StatutReparation.Termine, cloturee!.Statut);
        Assert.NotNull(cloturee.DateCloture);
        Assert.Equal(80m, cloturee.Montant);
    }

    [Fact]
    public async Task CloturerAsync_AlreadyClosed_ReturnsImpossible()
    {
        var service = CreateService();
        var id = await CreateClosedAsync(service);

        Assert.Equal(ResultatOperation.Impossible, await service.CloturerAsync(id, new CloturerReparationRequest(10m)));
    }

    [Fact]
    public async Task CloturerAsync_UnknownReparation_ReturnsIntrouvable()
    {
        var service = CreateService();

        Assert.Equal(ResultatOperation.Introuvable, await service.CloturerAsync(9999, new CloturerReparationRequest(10m)));
    }

    [Fact]
    public async Task ArchiverAsync_OpenReparation_ReturnsImpossible()
    {
        var service = CreateService();
        var cree = await service.CreateAsync(CreateRequest());

        Assert.Equal(ResultatOperation.Impossible, await service.ArchiverAsync(cree!.Id));
    }

    [Fact]
    public async Task ArchiverAsync_ClosedReparation_MovesItToArchives()
    {
        var service = CreateService();
        var id = await CreateClosedAsync(service);

        var resultat = await service.ArchiverAsync(id);

        Assert.Equal(ResultatOperation.Ok, resultat);
        Assert.Empty(await service.GetAllAsync(archivees: false));
        Assert.Single(await service.GetAllAsync(archivees: true));
    }
}