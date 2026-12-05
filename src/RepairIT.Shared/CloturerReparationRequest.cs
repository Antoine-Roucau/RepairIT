using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared;

// donnees envoyees pour cloturer une reparation (montant facture au client)
public sealed record CloturerReparationRequest(
    [Range(typeof(decimal), "0", "100000")] decimal Montant);