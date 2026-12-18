namespace RepairIT.Shared;

public sealed record PerformanceMoisDto(
    int Annee,
    int Mois,
    decimal ChiffreAffaires,
    int NombreVentes,
    decimal Objectif,
    decimal PourcentageObjectif,
    decimal ProjectionFinDeMois,
    bool ObjectifAtteignable);