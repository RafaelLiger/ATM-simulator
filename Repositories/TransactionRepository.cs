
using ATM_simulator.Data;
using ATM_simulator.Models;

using Microsoft.EntityFrameworkCore;

namespace ATM_simulator.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly ATM_simulatorContext _context;
    public TransactionRepository(ATM_simulatorContext context)
    {
        _context = context;
    }

    public async Task AddTransaction(AccountTransaction transaction)
    {
        await _context.Transactions.AddAsync(transaction);
    
    }

    public async Task<List<AccountTransaction>> GetStatement(int accountId)
    {
        // retorna as transaçoes da conta referente ao ID
        return await _context.Transactions
        .Where(t => t.AccountId == accountId)
        .ToListAsync();
    }
}
