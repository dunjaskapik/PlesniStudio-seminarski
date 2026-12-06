using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PlesniStudioDAL.Entities;

namespace PlesniStudioDAL.Data;

public class PlesniStudioDbContext : IdentityDbContext<User>
{
    public PlesniStudioDbContext(DbContextOptions<PlesniStudioDbContext> options)
        : base(options) { }

    public DbSet<PlesniStil> PlesniStilovi => Set<PlesniStil>();
    public DbSet<Grupa>Grupe => Set<Grupa>();
    public DbSet<Trening>Treninzi => Set<Trening>();
    public DbSet<PrijavaNaTrening> PrijaveNaTrening => Set<PrijavaNaTrening>();
    public DbSet<Clanarina> Clanarine => Set<Clanarina>();

    protected override void OnModelCreating(ModelBuilder builder)
    {

        base.OnModelCreating(builder);

        builder.Entity<PlesniStil>()
            .HasIndex(s => s.Naziv)
            .IsUnique();

        builder.Entity<Grupa>()
            .Property(g => g.MesecnaCena)
            .HasColumnType("decimal(10,2)");

        builder.Entity<Clanarina>()
            .Property(c => c.Iznos)
            .HasColumnType("decimal(10,2)");

        builder.Entity<Grupa>()
            .HasOne(g => g.Trener)
            .WithMany (u => u.VodjenjeGrupe)
            .HasForeignKey(g => g.TrenerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<PrijavaNaTrening>()
            .HasOne(p => p.Clan)
            .WithMany(U => U.Prijave)
            .HasForeignKey(p => p.ClanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Clanarina>()
            .HasOne(c => c.Clan)
            .WithMany(u => u.Clanarine)
            .HasForeignKey(c => c.ClanId)
            .OnDelete(DeleteBehavior.Restrict);


    }
}