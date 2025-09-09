using MathQuestMain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MathQuestMain.Data
{
    public class ApplicationDbContext : IdentityDbContext<Account>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<LoginLog> LoginLogs => Set<LoginLog>();
        public DbSet<RegistrationLog> RegistrationLogs => Set<RegistrationLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Account 관련 테이블 이름 변경
            builder.Entity<Account>(entity =>
            {
                entity.ToTable("Accounts");
                entity.Property(e => e.Name).HasMaxLength(100);
            });

            // LoginLog 테이블 설정
            builder.Entity<LoginLog>(entity =>
            {
                entity.ToTable("AccountLoginLogs");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
                entity.Property(e => e.IpAddress).HasMaxLength(45).IsRequired();
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.FailureReason).HasMaxLength(100);

                // Account와의 관계 설정
                entity.HasOne(e => e.Account)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                // 인덱스 설정 (성능 최적화)
                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => e.LoginAttemptTime);
                entity.HasIndex(e => new { e.UserId, e.LoginAttemptTime });
            });

            // RegistrationLog 테이블 설정
            builder.Entity<RegistrationLog>(entity =>
            {
                entity.ToTable("AccountRegistrationLogs");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.IpAddress).HasMaxLength(45).IsRequired();
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.FailureReason).HasMaxLength(100);
                entity.Property(e => e.ReferrerUrl).HasMaxLength(100);
                entity.Property(e => e.RegistrationSource).HasMaxLength(50);

                // Account와의 관계 설정 (선택적)
                entity.HasOne(e => e.Account)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.SetNull);

                // 인덱스 설정
                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => e.AttemptTime);
                entity.HasIndex(e => e.IsSuccess);
                entity.HasIndex(e => new { e.IsSuccess, e.AttemptTime });
            });
            
            // Identity 관련 테이블들을 Account 전용으로 변경
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>(entity =>
            {
                entity.ToTable("AccountRoles");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("AccountUserRoles");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("AccountUserClaims");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("AccountUserLogins");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>(entity =>
            {
                entity.ToTable("AccountUserTokens");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("AccountRoleClaims");
            });
        }
    }
}
