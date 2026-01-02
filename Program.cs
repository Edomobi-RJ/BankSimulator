using System;
using System.Collections.Generic;

class Program
{
    static List<BankAccount> accounts = new List<BankAccount>();

    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- Bank Simulator ---");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Show Account Info");
            Console.WriteLine("5. Exit");
            Console.WriteLine("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateAccount();
                    break;
                case "2":
                    Deposit();
                    break;
                case "3":
                    Withdraw();
                    break;
                case "4":
                    ShowAccountInfo();
                    break;
                case "5":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;             
            }
        }
    }

    static void CreateAccount()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();
        Console.Write("Enter initial deposit: ");
        decimal initial = decimal.Parse(Console.ReadLine());
        BankAccount account = new BankAccount(name, initial);
        accounts.Add(account);
        Console.WriteLine($"Account created! Your account number: {account.AccountNumber}");
    }

    static BankAccount FindAccount()
    {
        Console.Write("Enter account number: ");
        int accNum = int.Parse(Console.ReadLine());
        foreach (var acc in accounts)
        {
            if (acc.AccountNumber == accNum)
                return acc;
        }
        Console.WriteLine("Account not found.");
        return null;
    }

    static void Deposit()
    {
        var acc = FindAccount();
        if (acc != null)
        {
            Console.Write("Enter deposit amount: ");
            decimal amount = decimal.Parse(Console.ReadLine());
            acc.Deposit(amount);
        }
    }

    static void Withdraw()
    {
        var acc = FindAccount();
        if (acc != null)
        {
            Console.Write("Enter withdrawal amount: ");
            decimal amount = decimal.Parse(Console.ReadLine());
            acc.Withdraw(amount);
        }
    }

    static void ShowAccountInfo()
    {
        var acc = FindAccount();
        if (acc !=null)
            acc.ShowInfo();
    }
}
