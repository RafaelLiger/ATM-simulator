
using ATM_simulator.Data;
using ATM_simulator.Models;
using Microsoft.EntityFrameworkCore;


namespace ATM_simulator.Repositories;

public class AccountRepository
{
    private readonly ATM_simulatorContext _context;
    public AccountRepository(ATM_simulatorContext context)
    {
        _context = context;
    }


    public async Task<Account?> GetAccount(int numberAccount)
    {
        return await _context.Accounts.FirstOrDefaultAsync(a => a.NumberAccount == numberAccount);
    }

}
