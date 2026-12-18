using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Entite;

namespace RepairIT.SalesService.DB;

// creation et init de la BD des ventes
public static class SalesDbInitializer
{
    // prix des 5 ordinateurs de depart du CatalogService (index = OrdinateurId - 1)
    private static readonly decimal[] PrixOrdinateurs = [1299.99m, 1499.00m, 849.00m, 1599.00m, 499.99m];
    private const int NombreVentes = 72;
    private const int JoursEntreDeuxVentes = 5;
    private const int NombreClients = 4;
    private const int PremierGestionnaire = 2;
    private const int DernierGestionnaire = 5;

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

    private static Vente[] VentesDeDepart()
    {
        var aleatoire = new Random(42);
        var maintenant = DateTime.UtcNow;

        return Enumerable.Range(0, NombreVentes)
            .Select(i => NouvelleVente(
                date: maintenant.AddDays(-i * JoursEntreDeuxVentes),
                ordinateurId: aleatoire.Next(1, PrixOrdinateurs.Length + 1),
                clientId: aleatoire.Next(1, NombreClients + 1),
                utilisateurId: aleatoire.Next(PremierGestionnaire, DernierGestionnaire + 1),
                quantite: aleatoire.Next(1, 4)))
            .ToArray();
    }

    private static Vente NouvelleVente(DateTime date, int ordinateurId, int clientId, int utilisateurId, int quantite) => new()
    {
        DateVente = date,
        OrdinateurId = ordinateurId,
        ClientId = clientId,
        UtilisateurId = utilisateurId,
        Quantite = quantite,
        Montant = PrixOrdinateurs[ordinateurId - 1] * quantite
    };
}