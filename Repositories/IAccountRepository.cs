using ATM_simulator.Models;

namespace ATM_simulator.Repositories;

public interface IAccountRepository
{
    Task<Account?> GetAccount(int numberAccount);

    Task SaveChangesAsync();
}
