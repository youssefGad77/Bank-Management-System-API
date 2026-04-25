using Microsoft.EntityFrameworkCore;

namespace BankSystem.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(x =>
            {
                x.HasMany(x => x.Accounts).WithOne(x => x.Customer).HasForeignKey(x => x.CustomerID);

                x.HasOne(x => x.Card).WithOne(x => x.Customer).HasForeignKey<Card>(x => x.CustomerID);
            });
            modelBuilder.Entity<BankAccount>(x =>
            {
                x.HasMany(x => x.Transactions).WithOne(x => x.BankAccount).HasForeignKey(x => x.BankAccountID);
            });
        }
    }
}
