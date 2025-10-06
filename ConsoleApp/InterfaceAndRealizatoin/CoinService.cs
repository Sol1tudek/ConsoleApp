namespace ConsoleApp.Services;

public class CoinService : ICoin
{
    private decimal currentBalance;
    private decimal collectedMoney;
    private readonly List<Coin> validCoins;
    private readonly Dictionary<Coin, int> insertedCoins;

    public CoinService()
    {
        validCoins = new List<Coin> { Coin.one, Coin.two, Coin.five, Coin.ten, Coin.fifty, Coin.oneHundred };
        insertedCoins = new Dictionary<Coin, int>();
        collectedMoney = 0;
        currentBalance = 0;
    }
    
    public bool IsValidCoin(Coin coin) => validCoins.Contains(coin);

    public void addCoin(Coin amount)
    {
        if (IsValidCoin(amount))
        {
            currentBalance += (decimal)amount;
            insertedCoins[amount] = insertedCoins.GetValueOrDefault(amount, 0) + 1;
        }
    }

    public decimal getAmount() => currentBalance;

    private Dictionary<Coin, int> CalculateChange(decimal amount)
    {
        var change = new Dictionary<Coin, int>();
        decimal remaining = amount;

        foreach (Coin coin in validCoins.OrderByDescending(c => c))
        {
            if (remaining <= 0) break;

            decimal coinValue = (decimal)coin;
            int count = (int)(remaining / coinValue);

            if (count > 0)
            {
                change[coin] = count;
                remaining -= count * coinValue;
            }
        }

        return change;
    }

    public Dictionary<Coin, int> change()
    {
        var change = CalculateChange(currentBalance);
        currentBalance = 0;
        insertedCoins.Clear();
        return change;
    }

    // ИСПРАВЛЕННЫЙ МЕТОД - списывает только стоимость товара
    public void collectMoney(decimal amount)
    {
        if (amount <= currentBalance)
        {
            collectedMoney += amount;
            currentBalance -= amount;
        }
    }

    // Старый метод для обратной совместимости
    public void collectMoney()
    {
        collectedMoney += currentBalance;
        currentBalance = 0;
        insertedCoins.Clear();
    }
    
    public decimal getCollectedMoney() => collectedMoney;
}