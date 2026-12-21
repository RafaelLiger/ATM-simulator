using ATM_simulator.Models;
using Microsoft.EntityFrameworkCore;

namespace ATM_simulator.Data;

public class ATM_simulatorContext : DbContext
{

    public DbSet<Account> Accounts { get; set;}
    public DbSet<AccountTransaction> Transactions { get; set;}

    // protected override void OModelCreating(ModelBuilder modelBuilder)
    // {
    //     base.OnModelCreating(modelBuilder);
    // }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=ATM;Username=postgres;Password=868185;");
    }
}
