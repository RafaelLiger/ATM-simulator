using Microsoft.Extensions.DependencyInjection;

using ATM_simulator.Data;
using ATM_simulator.Repositories;
using ATM_simulator.Models;




var services = new ServiceCollection();

services.AddDbContext<ATM_simulatorContext>();

services.AddScoped<AccountRepository>();

var serviceProvider = services.BuildServiceProvider();

Account account = new Account();

account.Deposit(500);

Console.WriteLine($"Saldo: {account.Balance}");

account.Withdraw(100);

Console.WriteLine($"Saldo: {account.Balance}");


