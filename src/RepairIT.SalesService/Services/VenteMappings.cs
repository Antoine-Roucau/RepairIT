using RepairIT.SalesService.Entite;
using RepairIT.Shared;

namespace RepairIT.SalesService.Services;

// conversions entre Vente (entite) et VenteDto (DTO)
internal static class VenteMappings
{
    public static VenteDto ToDto(this Vente v) =>
        new(v.Id, v.DateVente, v.Montant, v.Quantite, v.ClientId, v.OrdinateurId, v.UtilisateurId);

    public static Vente ToEntity(this VenteRequest r) => new()
    {
        ClientId = r.ClientId,
        OrdinateurId = r.OrdinateurId,
        UtilisateurId = r.UtilisateurId,
        Quantite = r.Quantite,
        Montant = r.Montant
    };
}