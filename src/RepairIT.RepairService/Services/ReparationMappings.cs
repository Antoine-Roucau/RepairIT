using RepairIT.RepairService.Entite;
using RepairIT.Shared;

namespace RepairIT.RepairService.Services;

// conversions entre les entites et les DTO des reparations
internal static class ReparationMappings
{
    // TypeReparation doit etre charge (Include) pour avoir le libelle
    public static ReparationDto ToDto(this Reparation r) =>
        new(r.Id, r.DateDepot, r.DateCloture, r.Statut, r.Montant, r.ClientId, r.OrdinateurId, r.UtilisateurId,
            r.TypeReparationId, r.TypeReparation.Libelle, r.Description, r.EstArchivee);

    public static Reparation ToEntity(this ReparationRequest r) => new()
    {
        ClientId = r.ClientId,
        OrdinateurId = r.OrdinateurId,
        UtilisateurId = r.UtilisateurId,
        TypeReparationId = r.TypeReparationId,
        Description = r.Description
    };

    public static TypeReparationDto ToDto(this TypeReparation t) => new(t.Id, t.Libelle);
}