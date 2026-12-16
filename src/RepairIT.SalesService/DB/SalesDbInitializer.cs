using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Entite;

namespace RepairIT.SalesService.DB;

// creation et init de la BD des ventes
public static class SalesDbInitializer
{
    // prix des 5 ordinateurs de depart du CatalogService (index = OrdinateurId - 1)
    private static readonly decimal[] PrixOrdinateurs = [1299.99m, 1499.00m, 849.00m, 1599.00m, 499.99m];

    public static async Task InitialiserAsync(SalesDbContext context, ILogger logger, CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);

        if (await context.Ventes.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Ventes déjà initialisées, aucune donnée ajoutée");
            return;
        }

        var ventes = VentesDeDepart();
        context.Ventes.AddRange(ventes);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Ventes initialisées avec {Nombre} ventes", ventes.Length);
    }

    // Ventes de depart reparties sur les 4 derniers mois (pour avoir des donnees dans le tableau de bord)
    // ids des clients, ordinateurs et utilisateurs crees par les autres services
    private static Vente[] VentesDeDepart() =>
    [
        NouvelleVente(joursAvant: 110, ordinateurId: 1, clientId: 1, utilisateurId: 2),
        NouvelleVente(joursAvant: 102, ordinateurId: 5, clientId: 2, utilisateurId: 3, quantite: 2),
        NouvelleVente(joursAvant: 95, ordinateurId: 3, clientId: 3, utilisateurId: 2),
        NouvelleVente(joursAvant: 81, ordinateurId: 2, clientId: 4, utilisateurId: 4),
        NouvelleVente(joursAvant: 74, ordinateurId: 5, clientId: 1, utilisateurId: 5),
        NouvelleVente(joursAvant: 66, ordinateurId: 1, clientId: 2, utilisateurId: 3),
        NouvelleVente(joursAvant: 58, ordinateurId: 4, clientId: 3, utilisateurId: 2),
        NouvelleVente(joursAvant: 49, ordinateurId: 5, clientId: 4, utilisateurId: 4, quantite: 3),
        NouvelleVente(joursAvant: 41, ordinateurId: 3, clientId: 1, utilisateurId: 5),
        NouvelleVente(joursAvant: 33, ordinateurId: 1, clientId: 3, utilisateurId: 2),
        NouvelleVente(joursAvant: 25, ordinateurId: 2, clientId: 2, utilisateurId: 3),
        NouvelleVente(joursAvant: 18, ordinateurId: 5, clientId: 4, utilisateurId: 2),
        NouvelleVente(joursAvant: 11, ordinateurId: 1, clientId: 1, utilisateurId: 4),
        NouvelleVente(joursAvant: 6, ordinateurId: 3, clientId: 2, utilisateurId: 5, quantite: 2),
        NouvelleVente(joursAvant: 2, ordinateurId: 4, clientId: 3, utilisateurId: 3)
    ];

    private static Vente NouvelleVente(int joursAvant, int ordinateurId, int clientId, int utilisateurId, int quantite = 1) => new()
    {
        DateVente = DateTime.UtcNow.AddDays(-joursAvant),
        OrdinateurId = ordinateurId,
        ClientId = clientId,
        UtilisateurId = utilisateurId,
        Quantite = quantite,
        Montant = PrixOrdinateurs[ordinateurId - 1] * quantite
    };
}