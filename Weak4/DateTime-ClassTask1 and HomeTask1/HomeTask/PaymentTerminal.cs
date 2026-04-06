namespace HomeTask;

public class PaymentTerminal
{
    public double Money { get; set; } = 1000;

    public int LunchesSold { get; set; }
    public int CoffeesSold { get; set; }

    private double lunchPrice = 10;
    private double coffeePrice = 5;

    public double EatLunch(double cash)
    {
        if (cash >= lunchPrice)
        {
            Money += lunchPrice;
            LunchesSold++;
            return cash - lunchPrice;
        }
        return cash;
    }

    public double DrinkCoffee(double cash)
    {
        if (cash >= coffeePrice)
        {
            Money += coffeePrice;
            CoffeesSold++;
            return cash - coffeePrice;
        }
        return cash;
    }

    public bool EatLunch(PaymentCard card)
    {
        if (card.TakeMoney(lunchPrice))
        {
            LunchesSold++;
            return true;
        }
        return false;
    }

    public bool DrinkCoffee(PaymentCard card)
    {
        if (card.TakeMoney(coffeePrice))
        {
            CoffeesSold++;
            return true;
        }
        return false;
    }

    public void AddMoneyToCard(PaymentCard card, double amount)
    {
        if (amount > 0)
        {
            card.AddMoney(amount);
            Money += amount;
        }
    }
}