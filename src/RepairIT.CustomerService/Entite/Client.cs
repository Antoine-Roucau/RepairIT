namespace RepairIT.CustomerService.Entite;

// Entite Client
public class Client
{
    public int Id { get; set; }
    public required string Nom { get; set; }
    public required string Prenom { get; set; }
    public required string Telephone { get; set; }
    public string? Email { get; set; }
    public required string AdressePostale { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}