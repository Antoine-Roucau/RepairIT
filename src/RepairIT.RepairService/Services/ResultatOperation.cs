namespace RepairIT.RepairService.Services;

// resultat de cloturer / archiver : le controller le transforme en 204, 404 ou 409
public enum ResultatOperation
{
    Ok,
    Introuvable,
    Impossible
}