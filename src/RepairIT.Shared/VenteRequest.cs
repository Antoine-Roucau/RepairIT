using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared;

// donnees envoyees pour enregistrer une vente (Montant = prix total paye par le client)
public sealed record VenteRequest(
    [Range(1, int.MaxValue)] int ClientId,
    [Range(1, int.MaxValue)] int OrdinateurId,
    [Range(1, int.MaxValue)] int UtilisateurId,
    [Range(1, 100)] int Quantite,
    [Range(typeof(decimal), "0", "1000000")] decimal Montant);