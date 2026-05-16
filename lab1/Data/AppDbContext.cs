using Microsoft.EntityFrameworkCore;
using lab1.Models;

namespace lab1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "inventory.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}   