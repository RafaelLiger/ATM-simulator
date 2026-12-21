using ATM_simulator.Data;
using ATM_simulator.Repositories;
using Microsoft.Extensions.DependencyInjection;


var services = new ServiceCollection();

services.AddDbContext<ATM_simulatorContext>();

services.AddScoped<AccountRepository>();

var serviceProvider = services.BuildServiceProvider();


