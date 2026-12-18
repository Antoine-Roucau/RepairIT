namespace RepairIT.Shared;

public sealed record ChiffreAffairesMoisDto(
    int Annee,
    int Mois,
    decimal Total,
    int NombreVentes);