
using ATM_simulator.Data;
using ATM_simulator.Models;
using Microsoft.EntityFrameworkCore;


namespace ATM_simulator.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly ATM_simulatorContext _context;

    public AccountRepository(ATM_simulatorContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetAccount(int numberAccount)
    {
        // compara se o numero da conta bate com o do banco. Caso não, retorna null         
        return await _context.Accounts.FirstOrDefaultAsync(a => a.NumberAccount == numberAccount);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

}
