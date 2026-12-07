namespace RepairIT.RepairService.Entite;

// Entite TypeReparation (Diagnostic, Changement SSD...)
public class TypeReparation
{
    public int Id { get; set; }
    public required string Libelle { get; set; }
}