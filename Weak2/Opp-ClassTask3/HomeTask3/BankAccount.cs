using System;

namespace HomeTask3;

public class BankAccount
{
    private int _accountId;
    private decimal _balance;
    private string _ownerName = "";
    private bool _isFrozen;

    public BankAccount(int accountid, decimal balance, string owbername)
    {
        _accountId = accountid;
        _balance = balance;
        _ownerName = owbername;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount must be positive.");
            return;
        }

        if (_isFrozen)
        {
            Console.WriteLine("Account is frozen");
            return;
        }
        else
        {
            _balance+=amount;
            Console.WriteLine("Deposit succesful!");
        }
    }

    public void WithDraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount must be positive");
            return;
        }

        if (_isFrozen)
        {
            Console.WriteLine("Account is frozen!");
            return;
        }
        if (amount > _balance)
        {
            Console.WriteLine("Insufficient funds!");
        }

        else
        {
            _balance-=amount;
            Console.WriteLine("Withdraw succesful");
        }
    }

    public void FreezeAccount()
    {
        _isFrozen = true;
        Console.WriteLine("Account frozen!");
    }

    public void UnfreezeAccount()
    {
        _isFrozen = false;
        Console.WriteLine("Account unfrozen!");
    }
}
