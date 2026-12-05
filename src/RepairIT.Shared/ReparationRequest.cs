using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared;

// donnees envoyees pour enregistrer une reparation
public sealed record ReparationRequest(
    [Range(1, int.MaxValue)] int ClientId,
    [Range(1, int.MaxValue)] int OrdinateurId,
    [Range(1, int.MaxValue)] int UtilisateurId,
    [Range(1, int.MaxValue)] int TypeReparationId,
    [StringLength(500)] string? Description);