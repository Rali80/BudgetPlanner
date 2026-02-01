using Microsoft.EntityFrameworkCore;
using BudgetPlanner.Models;

namespace BudgetPlanner.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<AbsenceRecord> AbsenceRecords { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=budget_planner.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed default categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Lön", Type = TransactionType.Income },
                new Category { Id = 2, Name = "Bidrag", Type = TransactionType.Income },
                new Category { Id = 3, Name = "Mat", Type = TransactionType.Expense },
                new Category { Id = 4, Name = "Hus & drift", Type = TransactionType.Expense },
                new Category { Id = 5, Name = "Transport", Type = TransactionType.Expense },
                new Category { Id = 6, Name = "Fritid", Type = TransactionType.Expense },
                new Category { Id = 7, Name = "Barn", Type = TransactionType.Expense },
                new Category { Id = 8, Name = "Streaming-tjänster", Type = TransactionType.Expense }
            );
        }
    }
}
