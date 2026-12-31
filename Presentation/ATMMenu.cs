using ATM_simulator.Services;

namespace ATM_simulator.Presentation;

public class ATMMenu
{
    private readonly AccountService _accountService;

    private int _numberAccount;

    public ATMMenu(AccountService accountService)
    {
        _accountService = accountService;

        _numberAccount = ReadAccountNumber();
    }
    public void DisplayMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== CAIXA ELETRÔNICO =====");
        Console.WriteLine("1 - Consultar saldo");
        Console.WriteLine("2 - Realizar depósito");
        Console.WriteLine("3 - Realizar saque");
        Console.WriteLine("4 - Consultar extrato");
        Console.WriteLine("0 - Sair");
        Console.WriteLine("============================");
        Console.Write("Escolha uma opção: ");
    }

    public string ReadOption()
    {
        return Console.ReadLine() ?? string.Empty; 
    }

    public bool IsValidOption(string option)
    {
        return option == "0"
            || option == "1"
            || option == "2"
            || option == "3"
            || option == "4";
    }

    public async Task RunMenu()
    {
        while (true)
        {
            DisplayMenu();

            var option = ReadOption();
            
            if (!IsValidOption(option))
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
                continue;
            }

            if (option == "0")
            {
                Console.WriteLine("Encerrando o caixa eletrônico...");
                break;
            }

            if (option == "1")
            {
                await ShowBalance();
            }

            if (option == "2")
            {
                await MakeDeposit();
            }

            if (option == "3")
            {
                await MakeWithdraw();
            }

            if (option == "4")
            {
                await ShowStatement();
            }
        }
    }

    public int ReadAccountNumber()
    {
        Console.Write("Digite o número da conta: ");

        var input = Console.ReadLine();

        return int.Parse(input!);
    }

    public async Task ShowBalance()
    {
        var numberAccount = _numberAccount;

        var balance = await _accountService.GetBalance(numberAccount);

        Console.WriteLine($"Saldo disponível: R$ {balance:F2}");
    }

    public decimal ReadAmount()
    {
        Console.Write("Digite o valor: R$ ");

        var input = Console.ReadLine();

        return decimal.Parse(input!);
    }

    public async Task MakeDeposit()
    {
        var numberAccount = _numberAccount;

        var value = ReadAmount();

        await _accountService.Deposit(numberAccount, value);

        Console.WriteLine("Depósito realizado com sucesso!");
    }

    public async Task MakeWithdraw()
    {
        var numberAccount = _numberAccount;
        var value = ReadAmount();

        await _accountService.Withdraw(numberAccount, value);

        Console.WriteLine("Saque realizado com sucesso!");
    }

    public async Task ShowStatement()
    {
        var numberAccount = _numberAccount;

        var transactions = await _accountService.GetStatement(numberAccount);

        Console.WriteLine("\n===== EXTRATO =====");

        if (transactions.Count == 0)
        {
            Console.WriteLine("Nenhuma movimentação encontrada.");
            return;
        }

        foreach (var transaction in transactions)
        {
            Console.WriteLine(
                $"{transaction.DateTime:dd/MM/yyyy HH:mm} | " +
                $"{transaction.Type} | " +
                $"R$ {transaction.Value:F2}");
        }

        Console.WriteLine("===================");
    }
}