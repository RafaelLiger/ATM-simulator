
namespace ATM_simulator.Exceptions;

public class InvalidTransactionAmountException : Exception
{
    public InvalidTransactionAmountException(string message) : base(message)
    {
        
    }
}
