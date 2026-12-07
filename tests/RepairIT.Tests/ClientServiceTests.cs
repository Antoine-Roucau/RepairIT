using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RepairIT.CustomerService.DB;
using RepairIT.CustomerService.Services;
using RepairIT.Shared;

namespace RepairIT.Tests;

public class ClientServiceTests
{
    // BD en memoire differente pour chaque test, logger simule avec Moq
    private static ClientService CreateService()
    {
        var options = new DbContextOptionsBuilder<CustomerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var logger = new Mock<ILogger<ClientService>>();
        return new ClientService(new CustomerDbContext(options), logger.Object);
    }

    private static ClientRequest CreateRequest(string nom, string adresse = "12 rue de Paris, 75001 Paris") =>
        new(nom, "Jean", "0612345678", "jean@email.com", adresse);

    [Fact]
    public async Task CreateAsync_NewClient_IncreasesCount()
    {
        var service = CreateService();
        var countBefore = (await service.GetAllAsync()).Count;

        await service.CreateAsync(CreateRequest("Dupont"));

        Assert.Equal(countBefore + 1, (await service.GetAllAsync()).Count);
    }

    [Fact]
    public async Task UpdateAsync_ExistingClient_UpdatesData()
    {
        var service = CreateService();
        var cree = await service.CreateAsync(CreateRequest("Dupont"));

        var resultat = await service.UpdateAsync(cree.Id, CreateRequest("Durand"));

        Assert.True(resultat);
        Assert.Equal("Durand", (await service.GetByIdAsync(cree.Id))!.Nom);
    }

    [Fact]
    public async Task UpdateAsync_UnknownClient_ReturnsFalse()
    {
        var service = CreateService();

        Assert.False(await service.UpdateAsync(9999, CreateRequest("Durand")));
    }

    [Fact]
    public async Task ExportCsvAsync_WithClients_ContainsHeaderAndOneLinePerClient()
    {
        var service = CreateService();
        await service.CreateAsync(CreateRequest("Dupont"));
        await service.CreateAsync(CreateRequest("Durand"));

        var lignes = (await service.ExportCsvAsync()).Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(3, lignes.Length);
        Assert.StartsWith("Id;Nom;Prenom", lignes[0]);
        Assert.Contains("Dupont", lignes[1]);
    }

    [Fact]
    public async Task ExportCsvAsync_AddressWithSemicolon_IsQuoted()
    {
        var service = CreateService();
        await service.CreateAsync(CreateRequest("Dupont", "Bat A; 12 rue de Paris"));

        var csv = await service.ExportCsvAsync();

        // sinon le ; de l'adresse creerait une colonne en trop
        Assert.Contains("\"Bat A; 12 rue de Paris\"", csv);
    }
}