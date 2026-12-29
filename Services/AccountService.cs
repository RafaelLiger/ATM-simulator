
using ATM_simulator.Models;
using ATM_simulator.Repositories;
using ATM_simulator.Exceptions;

namespace ATM_simulator.Services;

public class AccountService
{
    private readonly IAccountRepository _accountRepository;

    private readonly ITransactionRepository  _transactionRepository;

    public AccountService(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<decimal> GetBalance(int numberAccount)
    {   
        // Busca no repositório utilizando o metodo do contrato
        var account = await _accountRepository.GetAccount(numberAccount);

        // Verificação
        if(account == null)
            throw new AccountNotFoundException("No account found.");
        
        return account.Balance;
    }
    
    public async Task Deposit(int numberAccount, decimal value)
    {
        var account = await _accountRepository.GetAccount(numberAccount);

        if(account == null)
            throw new AccountNotFoundException("no account found.");
        
        account.Deposit(value);

        var transaction = account.Transaction.Last(); // recupera a trasanção criada pelo deposito que acabou de criar.
        transaction.AccountId = account.Id; // define qual conta realizou o deposito

        await _transactionRepository.AddTransaction(transaction);

        await _accountRepository.SaveChangesAsync(); // Salva o saldo alterado e a transação pendente juntos

    }

    public async Task Withdraw(int numberAccount, decimal value)
    {
        var account = await _accountRepository.GetAccount(numberAccount);

        if(account == null)
            throw new AccountNotFoundException("no account found.");
        
        account.Withdraw(value);

        var transaction = account.Transaction.Last(); 
        transaction.AccountId = account.Id;     

        await _transactionRepository.AddTransaction(transaction);

        await _accountRepository.SaveChangesAsync(); 

    }

    public async Task<List<AccountTransaction>> GetStatement(int numberAccount)
    {
        var account = await _accountRepository.GetAccount(numberAccount); // recebe a conta no repositório pelo número

        if(account == null)
            throw new AccountNotFoundException("no account found.");

        return await _transactionRepository.GetStatement(account.Id); // retorna as transações do repositório pelo ID
    }
}