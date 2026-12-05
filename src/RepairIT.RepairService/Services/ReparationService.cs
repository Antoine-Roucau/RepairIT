using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.DB;
using RepairIT.Shared;

namespace RepairIT.RepairService.Services;

public sealed class ReparationService(RepairDbContext context, ILogger<ReparationService> logger) : IReparationService
{
    public async Task<IReadOnlyList<ReparationDto>> GetAllAsync(bool archivees = false, CancellationToken cancellationToken = default)
    {
        var reparations = await context.Reparations
            .AsNoTracking()
            .Include(r => r.TypeReparation)
            .Where(r => r.EstArchivee == archivees)
            .OrderByDescending(r => r.DateDepot)
            .ToListAsync(cancellationToken);

        return reparations.Select(r => r.ToDto()).ToList();
    }

    public async Task<ReparationDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var reparation = await context.Reparations
            .AsNoTracking()
            .Include(r => r.TypeReparation)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        return reparation?.ToDto();
    }

    public async Task<ReparationDto?> CreateAsync(ReparationRequest request, CancellationToken cancellationToken = default)
    {
        var type = await context.TypesReparation.FindAsync([request.TypeReparationId], cancellationToken);
        if (type is null)
        {
            logger.LogWarning("Enregistrement impossible : type de réparation {TypeId} introuvable", request.TypeReparationId);
            return null;
        }

        var reparation = request.ToEntity();
        reparation.TypeReparation = type;
        context.Reparations.Add(reparation);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Réparation {Id} enregistrée : {Type} pour le client {ClientId}", reparation.Id, type.Libelle, reparation.ClientId);
        return reparation.ToDto();
    }

    public async Task<ResultatOperation> CloturerAsync(int id, CloturerReparationRequest request, CancellationToken cancellationToken = default)
    {
        var reparation = await context.Reparations.FindAsync([id], cancellationToken);
        if (reparation is null)
        {
            logger.LogWarning("Clôture impossible : réparation {Id} introuvable", id);
            return ResultatOperation.Introuvable;
        }

        if (reparation.DateCloture is not null || reparation.EstArchivee)
        {
            logger.LogWarning("Clôture impossible : réparation {Id} déjà clôturée ou archivée", id);
            return ResultatOperation.Impossible;
        }

        reparation.Statut = StatutReparation.Termine;
        reparation.DateCloture = DateTime.UtcNow;
        reparation.Montant = request.Montant;
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Réparation {Id} clôturée pour {Montant} €", id, request.Montant);
        return ResultatOperation.Ok;
    }

    public async Task<ResultatOperation> ArchiverAsync(int id, CancellationToken cancellationToken = default)
    {
        var reparation = await context.Reparations.FindAsync([id], cancellationToken);
        if (reparation is null)
        {
            logger.LogWarning("Archivage impossible : réparation {Id} introuvable", id);
            return ResultatOperation.Introuvable;
        }

        // seule une reparation cloturee et pas encore archivee peut etre archivee
        if (reparation.DateCloture is null || reparation.EstArchivee)
        {
            logger.LogWarning("Archivage impossible : réparation {Id} non clôturée ou déjà archivée", id);
            return ResultatOperation.Impossible;
        }

        reparation.EstArchivee = true;
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Réparation {Id} archivée", id);
        return ResultatOperation.Ok;
    }

    public async Task<IReadOnlyList<TypeReparationDto>> GetTypesAsync(CancellationToken cancellationToken = default)
    {
        return await context.TypesReparation
            .AsNoTracking()
            .OrderBy(t => t.Libelle)
            .Select(t => t.ToDto())
            .ToListAsync(cancellationToken);
    }
}