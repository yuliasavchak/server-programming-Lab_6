using Microsoft.EntityFrameworkCore;
using ContractsService.Models;

namespace ContractsService.Data
{
    public class ContractsDbContext : DbContext
    {
        public ContractsDbContext(DbContextOptions<ContractsDbContext> options) : base(options) { }
        public DbSet<Contract> Contracts { get; set; }

        // Додаємо це налаштування для decimal
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Contract>()
                .Property(c => c.Salary)
                .HasColumnType("decimal(18,2)"); // 18 цифр всього, 2 після коми

            base.OnModelCreating(modelBuilder);
        }
    }
}