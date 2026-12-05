using RepairIT.Shared;

namespace RepairIT.RepairService.Services;

public interface IReparationService
{
    // archivees = false : reparations en cours / archivees = true : archives
    Task<IReadOnlyList<ReparationDto>> GetAllAsync(bool archivees = false, CancellationToken cancellationToken = default);
    Task<ReparationDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // Renvoie null si le type de reparation n'existe pas
    Task<ReparationDto?> CreateAsync(ReparationRequest request, CancellationToken cancellationToken = default);

    Task<ResultatOperation> CloturerAsync(int id, CloturerReparationRequest request, CancellationToken cancellationToken = default);
    Task<ResultatOperation> ArchiverAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TypeReparationDto>> GetTypesAsync(CancellationToken cancellationToken = default);
}