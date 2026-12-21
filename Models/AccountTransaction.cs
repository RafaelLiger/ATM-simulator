using ATM_simulator.Enums;

namespace ATM_simulator.Models;

public class AccountTransaction
{
    public int Id { get; set;}

    public decimal Value { get; set;}

    public TransactionType Type { get; set;}

    public DateTime DateTime { get; set;}

    public int AccountId {get; set;}

    public Account? Account { get; set;}
}
