using ConsoleApp;
using ConsoleApp.Services;

class Program
{
    static void Main()
    {
        var productRepo = new ProductRep();
        var coinService = new CoinService();
        var displayService = new Display();
        var machine = new Machine(productRepo, coinService, displayService);

        bool isRunning = true;
        bool isAdminMode = false;

        displayService.showWelcomeMessage();

        while (isRunning)
        {
            try
            {
                if (isAdminMode)
                {
                    ShowAdminMenu(machine, ref isAdminMode);
                }
                else
                {
                    ShowMainMenu(machine, ref isAdminMode, ref isRunning);
                }
            }
            catch (Exception ex)
            {
                displayService.showEror($"Ошибка: {ex.Message}");
                Console.WriteLine("Нажмите любую клавишу чтобы продолжить...");
                Console.ReadKey();
            }
        }
    }

    static void ShowMainMenu(Machine machine, ref bool isAdminMode, ref bool isRunning)
    {
        machine.ShowProducts();
        machine.ShowBalance();

        Console.WriteLine("\nГЛАВНОЕ МЕНЮ:");
        Console.WriteLine("1. Внести монеты");
        Console.WriteLine("2. Купить товар");
        Console.WriteLine("3. Вернуть сдачу");
        Console.WriteLine("4. Отменить операцию");
        Console.WriteLine("5. Режим администратора");
        Console.WriteLine("6. Выход");
        Console.Write("Выберите опцию: ");

        string choice = Console.ReadLine();
        ProcessMainMenuChoice(choice, machine, ref isAdminMode, ref isRunning);
    }

    static void ProcessMainMenuChoice(string choice, Machine machine, ref bool isAdminMode, ref bool isRunning)
    {
        switch (choice)
        {
            case "1":
                InsertCoins(machine);
                break;
            case "2":
                SelectProduct(machine);
                break;
            case "3":
                machine.ReturnChange();
                break;
            case "4":
                machine.CancelTransaction();
                break;
            case "5":
                isAdminMode = true;
                break;
            case "6":
                isRunning = false;
                Console.WriteLine("Спасибо за использование!");
                break;
            default:
                Console.WriteLine("Неверная опция");
                break;
        }
        
        if (choice != "6")
        {
            Console.WriteLine("\nНажмите любую клавишу чтобы продолжить...");
            Console.ReadKey();
        }
    }

    static void InsertCoins(Machine machine)
    {
        Console.WriteLine("\nВНЕСЕНИЕ МОНЕТ:");
        Console.WriteLine("1. 1 рубль");
        Console.WriteLine("2. 2 рубля");
        Console.WriteLine("3. 5 рублей");
        Console.WriteLine("4. 10 рублей");
        Console.WriteLine("5. 50 рублей");
        Console.WriteLine("6. 100 рублей");
        Console.Write("Выберите монету: ");
        
        string coinChoice = Console.ReadLine();
        Coin? coin = coinChoice switch
        {
            "1" => Coin.one,
            "2" => Coin.two,
            "3" => Coin.five,
            "4" => Coin.ten,
            "5" => Coin.fifty,
            "6" => Coin.oneHundred,
            _ => null
        };

        if (coin.HasValue)
        {
            machine.AddCoin(coin.Value);
        }
        else
        {
            Console.WriteLine("Неверный выбор монеты");
        }
    }

    static void SelectProduct(Machine machine)
    {
        Console.Write("\nВведите название товара: ");
        string name = Console.ReadLine()?.ToLower();

        var result = machine.PurchaseProduct(name);
        
        switch (result)
        {
            case PurchaseResult.Success:
                Console.WriteLine("Товар выдан! Приятного аппетита!");
                break;
            case PurchaseResult.ProductNotFound:
                Console.WriteLine("Товар не найден");
                break;
            case PurchaseResult.OutOfStock:
                Console.WriteLine("Товар закончился");
                break;
            case PurchaseResult.InsufficientFunds:
                Console.WriteLine("Недостаточно средств");
                machine.ShowBalance();
                break;
        }
    }

    static void ShowAdminMenu(Machine machine, ref bool isAdminMode)
    {
        machine.ShowAdminMenu();
        Console.Write("Выберите опцию: ");
        
        string choice = Console.ReadLine();
        ProcessAdminMenuChoice(choice, machine, ref isAdminMode);
        
        Console.WriteLine("\nНажмите любую клавишу чтобы продолжить...");
        Console.ReadKey();
    }

    static void ProcessAdminMenuChoice(string choice, Machine machine, ref bool isAdminMode)
    {
        switch (choice)
        {
            case "1":
                machine.ShowProducts();
                break;
            case "2":
                AddNewProduct(machine);
                break;
            case "3":
                RestockProduct(machine);
                break;
            case "4":
                Console.WriteLine("Удаление товара пока не реализовано");
                break;
            case "5":
                machine.CollectMoney();
                break;
            case "6":
                machine.ShowStatistics();
                break;
            case "7":
                isAdminMode = false;
                Console.WriteLine("Возврат в главное меню");
                break;
            default:
                Console.WriteLine("Неверная опция");
                break;
        }
    }

    static void AddNewProduct(Machine machine)
    {
        try
        {
            Console.Write("Введите название товара: ");
            string name = Console.ReadLine();
            Console.Write("Введите цену: ");
            decimal price = decimal.Parse(Console.ReadLine());
            Console.Write("Введите количество: ");
            ushort quantity = ushort.Parse(Console.ReadLine());

            machine.AddNewProduct(name, price, quantity);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при добавлении товара: {ex.Message}");
        }
    }

    static void RestockProduct(Machine machine)
    {
        try
        {
            Console.Write("Введите название товара для пополнения: ");
            string name = Console.ReadLine();
            Console.Write("Введите количество для добавления: ");
            ushort quantity = ushort.Parse(Console.ReadLine());

            machine.RestockProduct(name, quantity);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при пополнении: {ex.Message}");
        }
    }
}