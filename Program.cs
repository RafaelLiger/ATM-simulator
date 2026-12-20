using ATM_simulator.Data;
using ATM_simulator.Models;
using Microsoft.EntityFrameworkCore;

using var context = new ATM_simulatorContext();






var accounts = context.Accounts.ToList();

foreach (var account in accounts)
{
    Console.WriteLine($"Holder: {account.Holder}");
}