using System.ComponentModel.DataAnnotations;

namespace RepairIT.SalesService.Services;

public sealed class StatistiquesOptions
{
    public const string Section = "Statistiques";

    [Range(1, 50)]
    public int TopProduitsParDefaut { get; set; } = 5;

    [Range(1, 50)]
    public int NombreDernieresVentes { get; set; } = 10;

    [Range(1, 50)]
    public int TailleClassementParDefaut { get; set; } = 5;

    [Range(typeof(decimal), "1", "100000000")]
    public decimal ObjectifMensuel { get; set; } = 15000m;
}