using Microsoft.EntityFrameworkCore;
using ECommerce.Data.Models;

namespace ECommerce.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems {  get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<TransactionItem> TransactionItems { get; set; }
        public DbSet<Address> Address { get; set; }
        public DbSet<OwnedProduct> OwnedProducts { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<AdminRoleRequest> AdminRoleRequests { get; set; }
        public DbSet<XeroAccount> XeroAccounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Name).IsRequired();
            });

            modelBuilder.Entity<UserAccount>(entity =>
            {
                entity.HasKey(x => new { x.UserId, x.AccountId });
                entity.HasOne(ua => ua.User)
                .WithMany(u => u.UserAccounts)
                .HasForeignKey(ua => ua.UserId);

                entity.HasOne(ua => ua.Account)
                .WithMany(a => a.Users)
                .HasForeignKey(ua => ua.AccountId);

            });

            modelBuilder.Entity<Cart>(entity => {
                entity.HasKey(c => c.Id);
                entity.HasOne(c => c.Account)
                .WithOne(a => a.Cart)
                .HasForeignKey<Cart>(c => c.AccountId)
                .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Address>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.HasOne<Account>()
                .WithMany(ac => ac.Addresses)
                .HasForeignKey(a => a.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasKey(ci => ci.Id);
                entity.HasOne(ci => ci.Cart)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(ci => ci.Account)
                .WithMany(a => a.CartItems)
                .HasForeignKey(ci => ci.AccountId)
                .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasKey(w => w.Id);
                entity.HasOne(wl => wl.Account)
                .WithOne(a => a.Wishlist)
                .HasForeignKey<Wishlist>(w => w.AccountId)
                .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<WishlistItem>(entity =>
            {
                entity.HasKey(wi => wi.Id);
                entity.HasOne(wi => wi.Wishlist)
                .WithMany(w => w.Items)
                .HasForeignKey(wi => wi.WishlistId)
                .OnDelete(DeleteBehavior.NoAction);
       
                entity.HasOne(wi => wi.Product)
                .WithMany()
                .HasForeignKey(wi => wi.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(wi => wi.User)
                .WithMany()
                .HasForeignKey(wi => wi.UserId)
                .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(wi => wi.Account)
                    .WithMany()
                    .HasForeignKey(wi => wi.AccountId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasOne(p => p.Account)
                .WithMany()
                .HasForeignKey(p => p.AccountId);
                entity.Property(p => p.Amount)
                .HasPrecision(18, 2);
            });

            modelBuilder.Entity<PaymentMethod>(entity =>
            {
                entity.HasKey(pm => pm.Id);
                entity.HasOne(pm => pm.Account)
                .WithMany()
                .HasForeignKey(pm => pm.AccountId);
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.HasOne(t => t.Address)
                .WithMany()
                .HasForeignKey(t => t.AddressId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(t => t.Account)
                .WithMany()
                .HasForeignKey(t => t.AccountId);
                entity.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId);
                entity.Property(t => t.TotalAmount)
                .HasPrecision(18, 2);
            });

            modelBuilder.Entity<TransactionItem>(entity =>
            {
                entity.HasKey(ti => ti.Id);
                entity.HasOne(t => t.Transaction)
                .WithMany(ti => ti.Items)
                .HasForeignKey(ti => ti.TransactionId);

                entity.HasOne( ti => ti.Product)
                .WithMany()
                .HasForeignKey(ti => ti.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

                entity.Property(ti => ti.Price)
                .HasPrecision(18, 2);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price)
                .HasPrecision(18, 2);

            });

            modelBuilder.Entity<OwnedProduct>(entity =>
            {
                entity.Property(o => o.Price)
                    .HasPrecision(18, 2);
            });

            modelBuilder.Entity<XeroAccount>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasOne(x => x.Account)
                .WithMany()
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.Property(x => x.TenantId).IsRequired();
                entity.Property(x => x.AccessToken).IsRequired();
                entity.Property(x => x.RefreshToken).IsRequired();

            });

        }

    }
}
