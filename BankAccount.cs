using System;

class BankAccount
{
    public string AccountHolder { get; set; }
    public int AccountNumber { get; private set; }
    public decimal Balance { get; private set; }

    private static int accountCounter = 1000;

    public BankAccount(string name, decimal initialBalance)
    {
        AccountHolder = name;
        Balance = initialBalance;
        AccountNumber = accountCounter++;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"Deposited ${amount}. New balance: ${Balance}");
        }
        else
        {
            Console.WriteLine("Deposited must be positive.");
        }
    }
    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrew ${amount}. New balance: ${Balance}");
        }
        else
        {
            Console.WriteLine("Insufficient funds or invalid amount.");
        }
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Account #{AccountNumber}");
        Console.WriteLine($"Holder: {AccountHolder}");
        Console.WriteLine($"Balance: ${Balance}");
    }

}