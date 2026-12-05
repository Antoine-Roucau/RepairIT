using System.Text;
using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.DB;
using RepairIT.Shared;

namespace RepairIT.CustomerService.Services;

public sealed class ClientService(CustomerDbContext context, ILogger<ClientService> logger) : IClientService
{
    public async Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Clients
            .AsNoTracking()
            .OrderBy(c => c.Nom)
            .ThenBy(c => c.Prenom)
            .Select(c => c.ToDto())
            .ToListAsync(cancellationToken);
    }

    public async Task<ClientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = await context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        return client?.ToDto();
    }

    public async Task<ClientDto> CreateAsync(ClientRequest request, CancellationToken cancellationToken = default)
    {
        var client = request.ToEntity();
        context.Clients.Add(client);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Client {Id} créé : {Prenom} {Nom}", client.Id, client.Prenom, client.Nom);
        return client.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, ClientRequest request, CancellationToken cancellationToken = default)
    {
        var client = await context.Clients.FindAsync([id], cancellationToken);
        if (client is null)
        {
            logger.LogWarning("Modification impossible : client {Id} introuvable", id);
            return false;
        }

        client.AppliquerModifications(request);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Client {Id} modifié", id);
        return true;
    }

    public async Task<string> ExportCsvAsync(CancellationToken cancellationToken = default)
    {
        var clients = await GetAllAsync(cancellationToken);

        // separateur ; pour qu'Excel (en francais) ouvre directement le fichier en colonnes
        var csv = new StringBuilder();
        csv.AppendLine("Id;Nom;Prenom;Telephone;Email;AdressePostale;DateCreation");
        foreach (var c in clients)
        {
            csv.AppendLine(string.Join(';', c.Id, Champ(c.Nom), Champ(c.Prenom), Champ(c.Telephone),
                Champ(c.Email), Champ(c.AdressePostale), c.DateCreation.ToString("yyyy-MM-dd")));
        }

        logger.LogInformation("Export CSV de {Nombre} clients", clients.Count);
        return csv.ToString();
    }

    // met le champ entre guillemets s'il contient ; ou " (ex : une adresse)
    private static string Champ(string? valeur)
    {
        if (string.IsNullOrEmpty(valeur))
        {
            return "";
        }

        return valeur.Contains(';') || valeur.Contains('"')
            ? $"\"{valeur.Replace("\"", "\"\"")}\""
            : valeur;
    }
}