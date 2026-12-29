using ATM_simulator.Data;
using ATM_simulator.Repositories;
using ATM_simulator.Services;
using ATM_simulator.Presentation;

var context = new ATM_simulatorContext();

var accountRepository = new AccountRepository(context);
var transactionRepository = new TransactionRepository(context);

var accountService = new AccountService(
    accountRepository,
    transactionRepository
);

var menu = new ATMMenu(accountService);

await menu.RunMenu();

