using System;

class Program
{
    static void Main()
    {
        BankAccount konto = new BankAccount("Jan Kowalski", 1000);

        konto.Deposit(500);
        konto.Withdraw(200);
        konto.DisplayBalance();
    }
}
class BankAccount
{
    public string Owner { get; private set; }
    public decimal Balance { get; private set; }

    public BankAccount(string owner, decimal InitialBalance)
    {
        Owner = owner;
        Balance = InitialBalance;
    }
    public void Deposit(decimal amount)
    {
        Balance += amount;
        Console.WriteLine($"Wpłacono: {amount} zł");
    }
    public void Withdraw(decimal amount)
    {
        Balance -= amount;
        Console.WriteLine($"Wypłacono: {amount}zł");
    }
    public void DisplayBalance()
    {
        Console.WriteLine($"Balans wynosi: {Balance}zł");
    }
}