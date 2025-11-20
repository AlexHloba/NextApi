using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NextApi.Models;

namespace NextApi.Data
{
    public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.Property(e => e.FirstName)
                    .HasColumnName("first_name")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.LastName)
                    .HasColumnName("last_name")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .HasColumnType("timestamp with time zone")
                    .IsRequired();

                entity.Property(e => e.UpdatedAt)
                    .HasColumnName("updated_at")
                    .HasColumnType("timestamp with time zone");

                // Rename Identity columns to match our convention
                entity.Property(e => e.Id)
                    .HasColumnName("id");

                entity.Property(e => e.UserName)
                    .HasColumnName("user_name")
                    .HasMaxLength(256);

                entity.Property(e => e.NormalizedUserName)
                    .HasColumnName("normalized_user_name")
                    .HasMaxLength(256);

                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(256);

                entity.Property(e => e.NormalizedEmail)
                    .HasColumnName("normalized_email")
                    .HasMaxLength(256);

                entity.Property(e => e.EmailConfirmed)
                    .HasColumnName("email_confirmed");

                entity.Property(e => e.PasswordHash)
                    .HasColumnName("password_hash");

                entity.Property(e => e.SecurityStamp)
                    .HasColumnName("security_stamp");

                entity.Property(e => e.ConcurrencyStamp)
                    .HasColumnName("concurrency_stamp");

                entity.Property(e => e.PhoneNumber)
                    .HasColumnName("phone_number");

                entity.Property(e => e.PhoneNumberConfirmed)
                    .HasColumnName("phone_number_confirmed");

                entity.Property(e => e.TwoFactorEnabled)
                    .HasColumnName("two_factor_enabled");

                entity.Property(e => e.LockoutEnd)
                    .HasColumnName("lockout_end");

                entity.Property(e => e.LockoutEnabled)
                    .HasColumnName("lockout_enabled");

                entity.Property(e => e.AccessFailedCount)
                    .HasColumnName("access_failed_count");
            });

            // RefreshToken configuration
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.ToTable("refresh_tokens");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Token)
                    .HasColumnName("token")
                    .IsRequired();

                entity.Property(e => e.Expires)
                    .HasColumnName("expires")
                    .HasColumnType("timestamp with time zone");

                entity.Property(e => e.Created)
                    .HasColumnName("created")
                    .HasColumnType("timestamp with time zone");

                entity.Property(e => e.CreatedByIp)
                    .HasColumnName("created_by_ip")
                    .HasMaxLength(45);

                entity.Property(e => e.Revoked)
                    .HasColumnName("revoked")
                    .HasColumnType("timestamp with time zone");

                entity.Property(e => e.RevokedByIp)
                    .HasColumnName("revoked_by_ip")
                    .HasMaxLength(45);

                entity.Property(e => e.ReplacedByToken)
                    .HasColumnName("replaced_by_token");

                entity.Property(e => e.UserId)
                    .HasColumnName("user_id");

                entity.HasOne(e => e.User)
                    .WithMany(u => u.RefreshTokens)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Rename Identity tables
            modelBuilder.Entity<IdentityRole<int>>().ToTable("roles");
            modelBuilder.Entity<IdentityUserRole<int>>().ToTable("user_roles");
            modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("user_claims");
            modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("user_logins");
            modelBuilder.Entity<IdentityRoleClaim<int>>().ToTable("role_claims");
            modelBuilder.Entity<IdentityUserToken<int>>().ToTable("user_tokens");
        }
    }
}