using Microsoft.EntityFrameworkCore;
using TheLearningChildTale.RazorPages.Models;

namespace TheLearningChildTale.RazorPages.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Cuento> Cuentos => Set<Cuento>();
    public DbSet<Parrafo> Parrafos => Set<Parrafo>();
    public DbSet<Favorito> Favoritos => Set<Favorito>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cuento>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).HasMaxLength(100);
            entity.Property(c => c.Titulo).HasMaxLength(200);
            entity.Property(c => c.Color1).HasMaxLength(20);
            entity.Property(c => c.Color2).HasMaxLength(20);
            entity.HasIndex(c => c.Orden);
            entity.HasIndex(c => c.Frecuente);
        });

        modelBuilder.Entity<Parrafo>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.HasOne(p => p.Cuento)
                  .WithMany(c => c.Parrafos)
                  .HasForeignKey(p => p.CuentoId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(p => new { p.CuentoId, p.Orden });
        });

        modelBuilder.Entity<Favorito>(entity =>
        {
            entity.HasKey(f => new { f.VisitanteId, f.CuentoId });
            entity.Property(f => f.VisitanteId).HasMaxLength(64);
            entity.HasOne(f => f.Cuento)
                  .WithMany(c => c.Favoritos)
                  .HasForeignKey(f => f.CuentoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
