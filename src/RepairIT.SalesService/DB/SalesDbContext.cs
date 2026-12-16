using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Entite;

namespace RepairIT.SalesService.DB;

public class SalesDbContext(DbContextOptions<SalesDbContext> options) : DbContext(options)
{
    public DbSet<Vente> Ventes => Set<Vente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var vente = modelBuilder.Entity<Vente>();

        vente.Property(v => v.Montant).HasPrecision(10, 2);

        // l'historique et le tableau de bord filtrent et trient par date
        vente.HasIndex(v => v.DateVente);
    }
}