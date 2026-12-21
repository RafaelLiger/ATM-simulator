
using ATM_simulator.Data;
using ATM_simulator.Models;

using Microsoft.EntityFrameworkCore;

namespace ATM_simulator.Repositories;

public class TransactionRepository
{
    private readonly ATM_simulatorContext _context;
    public TransactionRepository(ATM_simulatorContext context)
    {
        _context = context;
    }

    public async Task AddTransaction(AccountTransaction transaction)
    {
        await _context.Transactions.AddAsync(transaction);
        await _context.SaveChangesAsync();
    }
}
