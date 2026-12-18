namespace RepairIT.Shared;

public sealed record ChiffreAffairesDto(
    DateOnly? Du,
    DateOnly? Au,
    decimal Total,
    int NombreVentes,
    decimal PanierMoyen);