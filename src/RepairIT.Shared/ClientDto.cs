namespace RepairIT.Shared;

// Client renvoye par l'API
public sealed record ClientDto(
    int Id,
    string Nom,
    string Prenom,
    string Telephone,
    string? Email,
    string AdressePostale,
    DateTime DateCreation);