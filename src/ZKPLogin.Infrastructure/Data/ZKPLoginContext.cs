using Microsoft.EntityFrameworkCore;
using ZKPLogin.Core.Models;

namespace ZKPLogin.Infrastructure.Data;

public class ZKPLoginContext : DbContext
{
    public ZKPLoginContext(DbContextOptions<ZKPLoginContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<ZKPChallenge> ZKPChallenges { get; set; }
    public DbSet<ZKPProof> ZKPProofs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordCommitment).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Salt).IsRequired().HasMaxLength(500);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // ZKP Challenge configuration
        modelBuilder.Entity<ZKPChallenge>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ChallengeValue).IsRequired().HasMaxLength(500);
            entity.HasIndex(e => e.UserId);
        });

        // ZKP Proof configuration
        modelBuilder.Entity<ZKPProof>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProofValue).IsRequired().HasMaxLength(500);
            entity.HasIndex(e => new { e.UserId, e.ChallengeId });
        });
    }
}
