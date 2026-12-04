using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfDatabaseFirst.Models;

public partial class BibliothequeContext : DbContext
{
    public BibliothequeContext()
    {
    }

    public BibliothequeContext(DbContextOptions<BibliothequeContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Auteur> Auteurs { get; set; }

    public virtual DbSet<Livre> Livres { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=BibliothequeDataFirst;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auteur>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Auteurs__3214EC07C69189F4");
        });

        modelBuilder.Entity<Livre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Livres__3214EC0749B2CD37");

            entity.HasOne(d => d.Auteur).WithMany(p => p.Livres)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Livres_Auteurs");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
