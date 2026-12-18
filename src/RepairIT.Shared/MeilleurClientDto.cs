namespace RepairIT.Shared;

public sealed record MeilleurClientDto(
    int ClientId,
    int NombreAchats,
    decimal ChiffreAffaires);