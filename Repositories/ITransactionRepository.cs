

using ATM_simulator.Models;

namespace ATM_simulator.Repositories;

public interface ITransactionRepository
{
    Task AddTransaction(AccountTransaction transaction);

    Task<List<AccountTransaction>> GetStatement(int accountID);
}
