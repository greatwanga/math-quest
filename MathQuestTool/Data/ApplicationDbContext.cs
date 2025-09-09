using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MathQuestTool.Models;

namespace MathQuestTool.Data
{
    public class ApplicationDbContext : IdentityDbContext<Admin>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Admin> Admins => Set<Admin>();
        public DbSet<AdminLoginLog> AdminLoginLogs => Set<AdminLoginLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Admin 테이블 설정
            builder.Entity<Admin>(entity =>
            {
                entity.ToTable("Admins");
                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.Department).HasMaxLength(100);
                entity.Property(e => e.AdminLevel).HasMaxLength(20);
            });

            // AdminLoginLog 테이블 설정
            builder.Entity<AdminLoginLog>(entity =>
            {
                entity.ToTable("AdminLoginLogs");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
                entity.Property(e => e.IpAddress).HasMaxLength(45).IsRequired();
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.FailureReason).HasMaxLength(100);

                // Admin과의 관계 설정
                entity.HasOne(e => e.Admin)
                      .WithMany()
                      .HasForeignKey(e => e.AdminId)
                      .OnDelete(DeleteBehavior.Cascade);

                // 인덱스 설정 (성능 최적화)
                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => e.LoginAttemptTime);
                entity.HasIndex(e => new { e.AdminId, e.LoginAttemptTime });
            });

            // Identity 관련 테이블들을 Admin 전용으로 변경
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>(entity =>
            {
                entity.ToTable("AdminRoles");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("AdminUserRoles");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("AdminUserClaims");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("AdminUserLogins");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>(entity =>
            {
                entity.ToTable("AdminUserTokens");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("AdminRoleClaims");
            });
        }
    }
}
