namespace ConsoleApp.Services;

public interface ICoin
{
    void addCoin(Coin amount);
    decimal getAmount();
    Dictionary<Coin, int> change();
    void collectMoney(); // Старый метод
    void collectMoney(decimal amount); // Новый метод со списанием определенной суммы
    decimal getCollectedMoney();
}