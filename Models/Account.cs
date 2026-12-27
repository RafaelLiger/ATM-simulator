namespace ATM_simulator.Models;

public class Account
{
    public int Id { get; set;}

    public string? Name { get; set;}

    public int NumberAccount { get; set;}

    public decimal Balance { get; private set;}

    public List<AccountTransaction> Transaction { get; set;} = [];

    public void Deposit(decimal value)
    {
        if(value <= 0)
        {
            throw new ArgumentException("The entered amount is invalid for deposit.");
        }

        Balance += value;
    }

    public void Withdraw(decimal value)
    {
        if(value <= 0)
        {
            throw new ArgumentException("The entered amount is invalid for withdraw.");
        }

        if(value > Balance)
        {
            throw new ArgumentException("Insufficient funds.");
        }

        Balance -= value;
    }
}