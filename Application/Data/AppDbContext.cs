using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Application.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    // public DbSet<RefreshToken> RefreshTokens { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User Entity Configuration
        modelBuilder.Entity<User>()
            .HasKey(u => u.Id);

        modelBuilder.Entity<User>()
            .ToTable("users");

        modelBuilder.Entity<User>()
            .Property(u => u.Id)
            .HasColumnName("id");

        modelBuilder.Entity<User>()
            .Property(u => u.Email)
            .HasColumnName("email")
            .IsRequired()
            .HasMaxLength(255);

        modelBuilder.Entity<User>()
            .Property(u => u.PasswordHash)
            .HasColumnName("password")
            .IsRequired();

        modelBuilder.Entity<User>()
            .Property(u => u.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // RefreshToken Entity Configuration
        // modelBuilder.Entity<RefreshToken>()
        //     .HasKey(rt => rt.Id);

        // modelBuilder.Entity<RefreshToken>()
        //     .ToTable("refresh_tokens");

        // modelBuilder.Entity<RefreshToken>()
        //     .Property(rt => rt.Id)
        //     .HasColumnName("id");

        // modelBuilder.Entity<RefreshToken>()
        //     .Property(rt => rt.Token)
        //     .HasColumnName("token")
        //     .IsRequired();

        // modelBuilder.Entity<RefreshToken>()
        //     .Property(rt => rt.Expires)
        //     .HasColumnName("expires");

        // modelBuilder.Entity<RefreshToken>()
        //     .Property(rt => rt.Created)
        //     .HasColumnName("created")
        //     .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // modelBuilder.Entity<RefreshToken>()
        //     .Property(rt => rt.CreatedByIp)
        //     .HasColumnName("created_by_ip");

        // modelBuilder.Entity<RefreshToken>()
        //     .Property(rt => rt.Revoked)
        //     .HasColumnName("revoked");

        // modelBuilder.Entity<RefreshToken>()
        //     .Property(rt => rt.RevokedByIp)
        //     .HasColumnName("revoked_by_ip");

        // modelBuilder.Entity<RefreshToken>()
        //     .Property(rt => rt.ReplacedByToken)
        //     .HasColumnName("replaced_by_token");

        // modelBuilder.Entity<RefreshToken>()
        //     .Property(rt => rt.UserId)
        //     .HasColumnName("user_id");

        // modelBuilder.Entity<RefreshToken>()
        //     .HasIndex(rt => rt.Token)
        //     .IsUnique();

        // User -> RefreshToken Relationship (One-to-Many)
        // modelBuilder.Entity<RefreshToken>()
        //     .HasOne(rt => rt.User)
        //     .WithMany(u => u.RefreshTokens)
        //     .HasForeignKey(rt => rt.UserId)
        //     .OnDelete(DeleteBehavior.Cascade);
    }
}
