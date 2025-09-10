using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using MathQuest.Domain.Entities;
using MathQuest.Infrastructure.Identity;

namespace MathQuest.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<LoginLog> LoginLogs => Set<LoginLog>();
    public DbSet<RegistrationLog> RegistrationLogs => Set<RegistrationLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>().ToTable("Users");
        builder.Entity<IdentityRole>().ToTable("Roles");
        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");

        builder.Entity<LoginLog>(e =>
        {
            e.ToTable("LoginLogs");
            e.HasKey(x => x.Id);
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.Property(x => x.IpAddress).HasMaxLength(45).IsRequired();
            e.Property(x => x.UserAgent).HasMaxLength(500);
            e.HasIndex(x => x.UserId);
            e.HasIndex(x => x.AttemptedAt);
        });

        builder.Entity<RegistrationLog>(e =>
        {
            e.ToTable("RegistrationLogs");
            e.HasKey(x => x.Id);
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.Property(x => x.Name).HasMaxLength(100);
            e.Property(x => x.IpAddress).HasMaxLength(45).IsRequired();
            e.Property(x => x.UserAgent).HasMaxLength(500);
            e.Property(x => x.ReferrerUrl).HasMaxLength(200);
            e.Property(x => x.Source).HasMaxLength(50);
            e.HasIndex(x => x.Email);
            e.HasIndex(x => x.AttemptedAt);
            e.HasIndex(x => x.IsSuccess);
        });
    }
}