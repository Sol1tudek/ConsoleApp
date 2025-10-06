namespace ConsoleApp.Services;

public class Display : IDisplay
{
    public void showProducts(IEnumerable<Product> products)
    {
        Console.WriteLine("\nДОСТУПНЫЕ ТОВАРЫ:");
        Console.WriteLine("-----------------------------------");
        Console.WriteLine("| Название       | Цена  | Кол-во |");
        Console.WriteLine("-----------------------------------");

        foreach (var product in products.OrderBy(p => p.name))
        {
            string status = product.count > 0 ? "+" : "-";
            Console.WriteLine($"| {product.name,-14} | {product.price,-5} | {product.count,-6} {status} |");
        }
        Console.WriteLine("-----------------------------------");
    }

    public void showBalance(decimal balance)
    {
        Console.WriteLine($"\nТЕКУЩИЙ БАЛАНС: {balance} руб.");
    }

    public void showMessage(string message)
    {
        Console.WriteLine($"\n{message}");
    }

    public void showWelcomeMessage()
    {
        Console.Clear();
        Console.WriteLine("ДОБРО ПОЖАЛОВАТЬ В ВЕНДИНГОВЫЙ АВТОМАТ");
        Console.WriteLine("======================================");
    }

    public void showEror(string error)
    {
        Console.WriteLine($"\nОШИБКА: {error}");
    }

    public void showChange(Dictionary<Coin, int> change)
    {
        if (!change.Any())
        {
            Console.WriteLine("\nСдачи нет");
            return;
        }
        Console.WriteLine("\nВАША СДАЧА:");
        foreach (var coin in change.OrderByDescending(c => c.Key))
        {
            Console.WriteLine($"  {coin.Key} руб. x {coin.Value}");
        }
    }

    public void showAdmin()
    {
        Console.WriteLine("\nМЕНЮ АДМИНИСТРАТОРА:");
        Console.WriteLine("1. Просмотреть все товары");
        Console.WriteLine("2. Добавить новый товар");
        Console.WriteLine("3. Пополнить товар");
        Console.WriteLine("4. Удалить товар");
        Console.WriteLine("5. Собрать деньги");
        Console.WriteLine("6. Просмотреть статистику");
        Console.WriteLine("7. Вернуться в главное меню");
    }
}