using RepairIT.Shared;

namespace RepairIT.SalesService.Services;

public interface IVenteService
{
    // Historique des ventes, de la plus recente a la plus ancienne (filtres facultatifs)
    Task<IReadOnlyList<VenteDto>> GetHistoriqueAsync(DateOnly? du = null, DateOnly? au = null, int? clientId = null,
        CancellationToken cancellationToken = default);

    Task<VenteDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<VenteDto> CreateAsync(VenteRequest request, CancellationToken cancellationToken = default);
}