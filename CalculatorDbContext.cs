using Microsoft.EntityFrameworkCore;
namespace KalkulatorAPI;

public class CalculatorDbContext : DbContext
{
    public CalculatorDbContext(DbContextOptions<CalculatorDbContext> options)
        : base(options)
    {
    }

    public DbSet<Calculation> Calculations { get; set; }
}