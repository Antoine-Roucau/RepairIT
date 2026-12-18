namespace RepairIT.Shared;

public sealed record TableauDeBordDto(
    decimal ChiffreAffairesTotal,
    decimal ChiffreAffairesMoisEnCours,
    int NombreVentesMoisEnCours,
    IReadOnlyList<TopProduitDto> TopProduits,
    IReadOnlyList<VenteDto> DernieresVentes,
    PerformanceMoisDto PerformanceMois,
    IReadOnlyList<ClassementVendeurDto> ClassementVendeurs,
    IReadOnlyList<MeilleurClientDto> MeilleursClients);