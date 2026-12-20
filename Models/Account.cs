


namespace ATM_simulator.Models;

public class Account
{
    public int Id { get; set;} 

    public string? Holder { get; set;} 

    public int NumberAccount { get; set;} 

    public decimal Balance { get; private set;}

    public List<Transaction> Transactions { get; set;} = [];

    public void Withdraw(decimal value)
    {
            Balance += value;
    } 

    public void Deposit(decimal value)
    {
        Balance -= value;
    }  

}
