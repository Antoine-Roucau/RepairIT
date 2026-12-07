using RepairIT.Shared;

namespace RepairIT.CustomerService.Services;

public interface IClientService
{
    Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ClientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ClientDto> CreateAsync(ClientRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, ClientRequest request, CancellationToken cancellationToken = default);

    // Liste des clients au format CSV
    Task<string> ExportCsvAsync(CancellationToken cancellationToken = default);
}