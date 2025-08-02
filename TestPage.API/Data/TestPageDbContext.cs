using Microsoft.EntityFrameworkCore;
using TestPage.Domain.Entities;

namespace TestPage.API.Data
{
    public class TestPageDbContext : DbContext
    {
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<ReceiptDocument> ReceiptDocuments { get; set; }
        public DbSet<ReceiptResource> ReceiptResources { get; set; }
        public DbSet<StockBalance> StockBalances { get; set; }

        public TestPageDbContext(DbContextOptions<TestPageDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Индексы для уникальности
            modelBuilder.Entity<Resource>()
                .HasIndex(r => r.Name)
                .IsUnique();

            modelBuilder.Entity<Unit>()
                .HasIndex(u => u.Name)
                .IsUnique();

            modelBuilder.Entity<ReceiptDocument>()
                .HasIndex(d => d.Number)
                .IsUnique();

            // Составной ключ для баланса
            modelBuilder.Entity<StockBalance>()
                .HasKey(sb => new { sb.ResourceId, sb.UnitId });
        }
    }
}
