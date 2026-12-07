using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared;

// donnees envoyees pour creer ou modifier un client
public sealed record ClientRequest(
    [Required, StringLength(100)] string Nom,
    [Required, StringLength(100)] string Prenom,
    [Required, Phone, StringLength(20)] string Telephone,
    [EmailAddress, StringLength(200)] string? Email,
    [Required, StringLength(300)] string AdressePostale);