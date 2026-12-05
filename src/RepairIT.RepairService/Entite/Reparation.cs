using RepairIT.Shared;

namespace RepairIT.RepairService.Entite;

// Entite Reparation
// ClientId, OrdinateurId et UtilisateurId viennent des autres micro-services (pas de cle etrangere entre BD)
public class Reparation
{
    public int Id { get; set; }
    public DateTime DateDepot { get; set; } = DateTime.UtcNow;
    public DateTime? DateCloture { get; set; }
    public StatutReparation Statut { get; set; } = StatutReparation.EnAttente;
    public decimal Montant { get; set; }
    public int ClientId { get; set; }
    public int OrdinateurId { get; set; }
    public int UtilisateurId { get; set; }
    public int TypeReparationId { get; set; }
    public TypeReparation TypeReparation { get; set; } = null!;
    public string? Description { get; set; }
    public bool EstArchivee { get; set; }
}