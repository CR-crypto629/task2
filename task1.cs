using System;

public class BankAccount
{
    
    public string AccountNumber { get; }
    public string OwnerName { get; set; }

    private decimal _balance;

    public decimal Balance
    {
        get { return _balance; }
    }

    public BankAccount(string accountNumber, string ownerName)
    {
        AccountNumber = accountNumber;
        OwnerName = ownerName;
        _balance = 0; 
    }

    public BankAccount(string accountNumber, string ownerName, decimal initialBalance)
        : this(accountNumber, ownerName) // Call the first constructor
    {
        if (initialBalance >= 0)
        {
            _balance = initialBalance;
        }
        else
        {
            Console.WriteLine("Warning: Initial balance must be non-negative. Setting to 0.");
        }
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            _balance += amount;
            Console.WriteLine($"Deposited: {amount:C}. New balance: {_balance:C}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be positive.");
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount > 0)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
                Console.WriteLine($"Withdrew: {amount:C}. New balance: {_balance:C}");
            }
            else
            {
                Console.WriteLine($"Withdrawal failed: Insufficient funds. Current balance: {_balance:C}");
            }
        }
        else
        {
            Console.WriteLine("Withdrawal amount must be positive.");
        }
    }
}

public static class Task1Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Task 1 Demo: BankAccount ---");
        BankAccount acc1 = new BankAccount("123", "Ali");
        Console.WriteLine($"Account created for {acc1.OwnerName} (ID: {acc1.AccountNumber}).");
        acc1.Deposit(500);
        acc1.Withdraw(200);
        Console.WriteLine($"Final Balance: {acc1.Balance:C}"); 
        Console.WriteLine(new string('-', 30));
    }
}