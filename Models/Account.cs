


namespace ATM_simulator.Models;

public class Account
{
    public int Id { get; set;} 

    public string? Holder { get; set;} 

    public int NumberAccount { get; set;} 

    public decimal Balance { get; private set;}

    public List<AccountTransaction> Transactions { get; set;} = []; 

}
