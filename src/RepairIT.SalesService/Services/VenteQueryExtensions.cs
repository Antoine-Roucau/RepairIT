using RepairIT.SalesService.Entite;

namespace RepairIT.SalesService.Services;

internal static class VenteQueryExtensions
{
    public static IQueryable<Vente> FiltrerParPeriode(this IQueryable<Vente> ventes, DateOnly? du, DateOnly? au)
    {
        if (du is not null)
        {
            var debut = du.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            ventes = ventes.Where(v => v.DateVente >= debut);
        }

        if (au is not null)
        {
            var fin = au.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            ventes = ventes.Where(v => v.DateVente < fin);
        }

        return ventes;
    }
}