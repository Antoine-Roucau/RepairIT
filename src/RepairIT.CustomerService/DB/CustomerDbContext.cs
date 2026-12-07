using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Entite;

namespace RepairIT.CustomerService.DB;

public class CustomerDbContext(DbContextOptions<CustomerDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var client = modelBuilder.Entity<Client>();

        client.Property(c => c.Nom).HasMaxLength(100).IsRequired();
        client.Property(c => c.Prenom).HasMaxLength(100).IsRequired();
        client.Property(c => c.Telephone).HasMaxLength(20).IsRequired();
        client.Property(c => c.Email).HasMaxLength(200);
        client.Property(c => c.AdressePostale).HasMaxLength(300).IsRequired();
    }
}