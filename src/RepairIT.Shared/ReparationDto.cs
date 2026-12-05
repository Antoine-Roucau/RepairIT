namespace RepairIT.Shared;

// Reparation renvoyee par l'API
public sealed record ReparationDto(
    int Id,
    DateTime DateDepot,
    DateTime? DateCloture,
    StatutReparation Statut,
    decimal Montant,
    int ClientId,
    int OrdinateurId,
    int UtilisateurId,
    int TypeReparationId,
    string TypeReparation,
    string? Description,
    bool EstArchivee);