

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Quiz2_Issue1.Domain.Entities;
using Quiz2_Issue1.Infrastructures.Configurations;

namespace Quiz2_Issue1.Persistence
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=DESKTOP-DSN9OLT\SQLEXPRESS;Database=Quiz2-BankDb;Integrated Security=true;TrustServerCertificate=true;"
            );
        }

        public DbSet<Card> Cards { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CardConfig());
            modelBuilder.ApplyConfiguration(new TransactionConfig());
        }
    }
}
