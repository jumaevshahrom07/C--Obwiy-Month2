namespace Task3;

public class BanksAccount
{
    public int AccountNumber { get; set; }
    private decimal Balance = 0;
    public string Owner { get; set; }

    public BanksAccount(int accountNumber, string owner, decimal balance)
    {
        AccountNumber = accountNumber;
        Owner = owner;
        Balance = balance;
    }

    public void TopUp(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Sumton boyad kaloni 0 bowa!");
            return;
        }
        Balance += amount;
        Console.WriteLine($"Dar balans + wid {amount}.");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Sumi megiriftagiton boyad kaloni 0 bowa!");
            return;
        }
        if (amount > Balance)
        {
            Console.WriteLine("Dar kartaton iqa sum nest!");
            return;
        }
        Balance -= amount;
        Console.WriteLine($"Giriftagimon {amount}.");
        Console.WriteLine($"Ostatkaw: {Balance}");
    }

    public decimal PrintStatement()
    {
        Console.WriteLine($"AccountNumber: {AccountNumber}, Balance: {Balance} Owner: {Owner}");
        return Balance;
    }
}
