using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Entite;
using RepairIT.Shared;

namespace RepairIT.RepairService.DB;

// creation et init de la BD des reparations
public static class RepairDbInitializer
{
    public static async Task InitialiserAsync(RepairDbContext context, ILogger logger, CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);

        if (await context.TypesReparation.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Réparations déjà initialisées, aucune donnée ajoutée");
            return;
        }

        var types = TypesDeDepart();
        context.TypesReparation.AddRange(types);
        context.Reparations.AddRange(ReparationsDeDepart(types));
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Réparations initialisées avec {Nombre} types de réparation", types.Length);
    }

    // Types de reparation donnes dans le sujet
    private static TypeReparation[] TypesDeDepart() =>
    [
        new() { Libelle = "Diagnostic" },
        new() { Libelle = "Réinstallation Windows" },
        new() { Libelle = "Nettoyage complet" },
        new() { Libelle = "Changement écran" },
        new() { Libelle = "Changement SSD" },
        new() { Libelle = "Changement RAM" },
        new() { Libelle = "Changement batterie" },
        new() { Libelle = "Suppression virus" },
        new() { Libelle = "Récupération de données" }
    ];

    // Reparations de depart (ids des clients, ordinateurs et utilisateurs crees par les autres services)
    private static Reparation[] ReparationsDeDepart(TypeReparation[] types) =>
    [
        new() { ClientId = 1, OrdinateurId = 1, UtilisateurId = 2, TypeReparation = types[0], Description = "Ne s'allume plus" },
        new() { ClientId = 2, OrdinateurId = 2, UtilisateurId = 3, TypeReparation = types[4], Statut = StatutReparation.EnCours, Description = "Disque trop lent" },
        new()
        {
            ClientId = 3, OrdinateurId = 5, UtilisateurId = 2, TypeReparation = types[7], Statut = StatutReparation.Termine,
            Montant = 49.90m, DateCloture = DateTime.UtcNow, Description = "Publicités au démarrage"
        }
    ];
}