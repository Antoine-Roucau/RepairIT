using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Entite;

namespace RepairIT.CustomerService.DB;

// creation et init de la BD des clients
public static class CustomerDbInitializer
{
    public static async Task InitialiserAsync(CustomerDbContext context, ILogger logger, CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);

        if (await context.Clients.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Clients déjà initialisés, aucune donnée ajoutée");
            return;
        }

        var clients = ClientsDeDepart();
        context.Clients.AddRange(clients);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Clients initialisés avec {Nombre} clients", clients.Length);
    }

    // Clients de depart pour la BD
    private static Client[] ClientsDeDepart() =>
    [
        new() { Nom = "Martin", Prenom = "Lucas", Telephone = "0612345678", Email = "lucas.martin@email.com", AdressePostale = "12 rue de Paris, 75001 Paris" },
        new() { Nom = "Bernard", Prenom = "Chloe", Telephone = "0623456789", Email = "chloe.bernard@email.com", AdressePostale = "5 avenue Victor Hugo, 94200 Ivry-sur-Seine" },
        new() { Nom = "Petit", Prenom = "Hugo", Telephone = "0634567890", AdressePostale = "8 boulevard Voltaire, 75011 Paris" },
        new() { Nom = "Durand", Prenom = "Ines", Telephone = "0645678901", Email = "ines.durand@email.com", AdressePostale = "21 rue Nationale, 92100 Boulogne-Billancourt" }
    ];
}