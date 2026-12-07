using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Entite;

namespace RepairIT.RepairService.DB;

public class RepairDbContext(DbContextOptions<RepairDbContext> options) : DbContext(options)
{
    public DbSet<Reparation> Reparations => Set<Reparation>();
    public DbSet<TypeReparation> TypesReparation => Set<TypeReparation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var type = modelBuilder.Entity<TypeReparation>();
        type.ToTable("TypesReparation");
        type.Property(t => t.Libelle).HasMaxLength(100).IsRequired();
        type.HasIndex(t => t.Libelle).IsUnique();

        var reparation = modelBuilder.Entity<Reparation>();
        reparation.Property(r => r.Montant).HasPrecision(10, 2);
        reparation.Property(r => r.Description).HasMaxLength(500);

        // enum en string dans la BD (au lieu de int)
        reparation.Property(r => r.Statut).HasConversion<string>().HasMaxLength(20);

        // un type ne peut pas etre supprime s'il est utilise par une reparation
        reparation.HasOne(r => r.TypeReparation)
            .WithMany()
            .HasForeignKey(r => r.TypeReparationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}