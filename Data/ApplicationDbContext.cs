using Microsoft.EntityFrameworkCore;
using PontoAzul.Models;

namespace PontoAzul.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
    
    public DbSet<User> Users { get; set; }
    public DbSet<Ponto>  Pontos { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.CreatedAt)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<User>()
            .Property(u => u.UpdatedAt)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Ponto>()
            .Property(p => p.Hour)
            .HasColumnType("timestamp without time zone");
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is User && 
                        (e.State == EntityState.Added || e.State == EntityState.Modified));

        var tz = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        foreach (var entry in entries)
        {

            var nowBr = TimeZoneInfo.ConvertTime(DateTime.UtcNow, tz);
            nowBr = DateTime.SpecifyKind(nowBr, DateTimeKind.Unspecified);

            if (entry.State == EntityState.Added)
                ((User)entry.Entity).CreatedAt = nowBr;

            ((User)entry.Entity).UpdatedAt = nowBr;
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
    
}