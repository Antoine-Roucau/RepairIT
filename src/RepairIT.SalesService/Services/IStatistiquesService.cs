using RepairIT.Shared;

namespace RepairIT.SalesService.Services;

public interface IStatistiquesService
{
    Task<ChiffreAffairesDto> GetChiffreAffairesAsync(DateOnly? du = null, DateOnly? au = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ChiffreAffairesMoisDto>> GetChiffreAffairesParMoisAsync(int? annee = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TopProduitDto>> GetTopProduitsAsync(int? nombre = null, DateOnly? du = null, DateOnly? au = null,
        CancellationToken cancellationToken = default);

    Task<TableauDeBordDto> GetTableauDeBordAsync(CancellationToken cancellationToken = default);

    Task<string> ExportChiffreAffairesParMoisCsvAsync(int? annee = null, CancellationToken cancellationToken = default);

    Task<string> ExportTopProduitsCsvAsync(int? nombre = null, DateOnly? du = null, DateOnly? au = null,
        CancellationToken cancellationToken = default);

    Task<PerformanceMoisDto> GetPerformanceMoisAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClassementVendeurDto>> GetClassementVendeursAsync(int? nombre = null, DateOnly? du = null,
        DateOnly? au = null, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MeilleurClientDto>> GetMeilleursClientsAsync(int? nombre = null, DateOnly? du = null,
        DateOnly? au = null, CancellationToken cancellationToken = default);
}