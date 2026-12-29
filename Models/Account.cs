using ATM_simulator.Enums;
using ATM_simulator.Exceptions;

namespace ATM_simulator.Models;

public class Account
{
    public int Id { get; set;}

    public string? Name { get; set;}

    public int NumberAccount { get; set;}

    public decimal Balance { get; private set;}
    
    // guarda objetos de trasação
    private readonly List<AccountTransaction> _transactions = []; 

    // Interface que representa uma coleção que pode ser consultada, mas não oferece métodos para adicionar ou remover elementos.
    public IReadOnlyCollection<AccountTransaction> Transaction => _transactions.AsReadOnly();  

    public void Deposit(decimal value)
    {
        if(value <= 0)
        {
            throw new InvalidTransactionAmountException("The entered amount is invalid for deposit.");
        }

        Balance += value;
        // Registra os depositos
        _transactions.Add(new AccountTransaction
        {
            Value = value,
            Type = TransactionType.Deposit,
            DateTime = DateTime.UtcNow    
        });
    }

    public void Withdraw(decimal value)
    {
        if(value <= 0)
        {
            throw new InvalidTransactionAmountException("The entered amount is invalid for withdraw.");
        }

        if(value > Balance)
        {
            throw new InsufficientBalanceException("Insufficient funds.");
        }

        Balance -= value;
        // Registra os saques
        _transactions.Add(new AccountTransaction
        {
            Value = value,
            Type = TransactionType.Withdraw,
            DateTime = DateTime.UtcNow
        });
    }
}