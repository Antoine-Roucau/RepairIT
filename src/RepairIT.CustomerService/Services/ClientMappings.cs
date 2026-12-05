using RepairIT.CustomerService.Entite;
using RepairIT.Shared;

namespace RepairIT.CustomerService.Services;

// conversions entre Client (entite) et ClientDto (DTO)
internal static class ClientMappings
{
    public static ClientDto ToDto(this Client c) =>
        new(c.Id, c.Nom, c.Prenom, c.Telephone, c.Email, c.AdressePostale, c.DateCreation);

    public static Client ToEntity(this ClientRequest r) => new()
    {
        Nom = r.Nom,
        Prenom = r.Prenom,
        Telephone = r.Telephone,
        Email = r.Email,
        AdressePostale = r.AdressePostale
    };

    public static void AppliquerModifications(this Client c, ClientRequest r)
    {
        c.Nom = r.Nom;
        c.Prenom = r.Prenom;
        c.Telephone = r.Telephone;
        c.Email = r.Email;
        c.AdressePostale = r.AdressePostale;
    }
}