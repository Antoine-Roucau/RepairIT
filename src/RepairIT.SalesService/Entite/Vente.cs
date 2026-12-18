namespace RepairIT.SalesService.Entite;

// Entite Vente
// ClientId, OrdinateurId et UtilisateurId viennent des autres micro-services (pas de cle etrangere entre BD)
public class Vente
{
    public int Id { get; set; }
    public DateTime DateVente { get; set; } = DateTime.UtcNow;
    public decimal Montant { get; set; }
    public int Quantite { get; set; } = 1;
    public int ClientId { get; set; }
    public int OrdinateurId { get; set; }
    public int UtilisateurId { get; set; }
}