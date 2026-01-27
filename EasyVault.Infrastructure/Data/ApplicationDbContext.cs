using EasyVault.Domain.Entities;
using EasyVault.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace EasyVault.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppIdentityUser>
    {
        public ApplicationDbContext(DbContextOptions option) : base(option) { }


        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("Users"); // Different table name from Identity's AspNetUsers
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
                entity.HasIndex(e => e.Email).IsUnique();
            });
            modelBuilder.Entity<Wallet>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(w => w.ApplicationUser)
                      .WithMany(u => u.Wallets)
                      .HasForeignKey(w => w.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.UserId, e.Currency }).IsUnique();

                entity.Property(e => e.Balance)
                       .HasColumnType("decimal(18,2)")
                       .HasDefaultValue(0);

                entity.Property(e => e.Currency)
                       .IsRequired()
                       .HasMaxLength(3);

            });

            modelBuilder.Entity<Transaction>(entity =>
            {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => (e.Reference)).IsUnique();
            entity.HasIndex(e => (e.CreatedAt));

                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,6)");

                entity.Property(e => e.Currency).HasMaxLength(3);
                entity.Property(e => e.Reference).HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);

                entity.HasOne(t => t.FromWallet)              // Transaction has one FromWallet
                       .WithMany(w => w.SentTransactions)      // Wallet has many sent transactions
                       .HasForeignKey(t => t.FromWalletId)     // Foreign key is FromWalletId
                       .OnDelete(DeleteBehavior.Restrict)      // Don't delete transactions when wallet deleted
                       .IsRequired(false);                     // Nullable (deposits don't have FromWallet)


                entity.HasOne(t => t.ToWallet)                // Transaction has one ToWallet
                      .WithMany(w => w.ReceivedTransactions)  // Wallet has many received transactions
                      .HasForeignKey(t => t.ToWalletId)       // Foreign key is ToWalletId
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired(false);
            });
        }
    }
}
