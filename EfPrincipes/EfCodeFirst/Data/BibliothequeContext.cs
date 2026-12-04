using EfCodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCodeFirst.Data;

public class BibliothequeContext : DbContext
{
    // Un DbSet = une table dans la base de données
    public DbSet<Auteur> Auteurs => Set<Auteur>();
    public DbSet<Livre> Livres => Set<Livre>();

    // Où est la base ? Quel type de base ?
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;" +
            "Database=BibliothequeCodeFirst;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True");
    }

    // Règles supplémentaires sur les colonnes
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auteur>(entity =>
        {
            entity.Property(a => a.Prenom).IsRequired().HasMaxLength(50);
            entity.Property(a => a.Nom).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Livre>(entity =>
        {
            entity.Property(l => l.Titre).IsRequired().HasMaxLength(200);
        });
    }
}
