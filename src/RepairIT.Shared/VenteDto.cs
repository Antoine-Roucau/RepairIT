namespace RepairIT.Shared;

// Vente renvoyee par l'API
public sealed record VenteDto(
    int Id,
    DateTime DateVente,
    decimal Montant,
    int Quantite,
    int ClientId,
    int OrdinateurId,
    int UtilisateurId);