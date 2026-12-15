


namespace ATM_simulator.Models;

abstract class Account(int id, string name, int numberAccount, decimal balance)
{
    private int Id { get; set;} = id;

    public string? Name { get; set;} = name;

    protected int NumberAccount { get; set;} = numberAccount;

    private decimal Balance { get; set;} = balance;

    public decimal Withdraw()
    {
            
        return 1;
    } 

    public decimal Deposit()
    {
        return 1;
    }  

}
