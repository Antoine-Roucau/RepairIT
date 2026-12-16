using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.DB;
using RepairIT.Shared;

namespace RepairIT.SalesService.Services;

public sealed class VenteService(SalesDbContext context, ILogger<VenteService> logger) : IVenteService
{
    public async Task<IReadOnlyList<VenteDto>> GetHistoriqueAsync(DateOnly? du = null, DateOnly? au = null, int? clientId = null,
        CancellationToken cancellationToken = default)
    {
        var ventes = context.Ventes.AsNoTracking();

        // les dates sont converties en UTC (PostgreSQL refuse les dates sans fuseau)
        if (du is not null)
        {
            var debut = du.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            ventes = ventes.Where(v => v.DateVente >= debut);
        }

        // "au" est inclus : on prend tout ce qui est avant le jour suivant
        if (au is not null)
        {
            var fin = au.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            ventes = ventes.Where(v => v.DateVente < fin);
        }

        if (clientId is not null)
        {
            ventes = ventes.Where(v => v.ClientId == clientId);
        }

        return await ventes
            .OrderByDescending(v => v.DateVente)
            .Select(v => v.ToDto())
            .ToListAsync(cancellationToken);
    }

    public async Task<VenteDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var vente = await context.Ventes
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

        return vente?.ToDto();
    }

    public async Task<VenteDto> CreateAsync(VenteRequest request, CancellationToken cancellationToken = default)
    {
        var vente = request.ToEntity();
        context.Ventes.Add(vente);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Vente {Id} enregistrée : {Quantite} x ordinateur {OrdinateurId} pour le client {ClientId} ({Montant} €)",
            vente.Id, vente.Quantite, vente.OrdinateurId, vente.ClientId, vente.Montant);
        return vente.ToDto();
    }
}