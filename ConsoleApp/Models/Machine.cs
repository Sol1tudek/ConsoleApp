using ConsoleApp.Services;

namespace ConsoleApp;

public class Machine
{
    private readonly IProduct _product;
    private readonly ICoin _coin;
    private readonly IDisplay _display;

    public Machine(IProduct product, ICoin coin, IDisplay display)
    {
        _product = product;
        _coin = coin;
        _display = display;
    }

    public void ShowProducts()
    {
        var products = _product.getAllProducts().Values;
        _display.showProducts(products);
    }

    public void ShowBalance()
    {
        _display.showBalance(_coin.getAmount());
    }

    public void AddCoin(Coin coin)
    {
        _coin.addCoin(coin);
        ShowBalance();
    }

    public PurchaseResult PurchaseProduct(string productName)
    {
        var product = _product.getProduct(productName);
    
        if (product == null)
            return PurchaseResult.ProductNotFound;
    
        if (product.count <= 0)
            return PurchaseResult.OutOfStock;
    
        if (_coin.getAmount() < product.price)
            return PurchaseResult.InsufficientFunds;

        // Process purchase
        product.count--;
        
        // ИСПРАВЛЕНИЕ: списываем только стоимость товара, а не весь баланс
        _coin.collectMoney(product.price);
        
        _display.showMessage($"Куплено: {product.name} за {product.price} руб.");
        _display.showBalance(_coin.getAmount()); // Показываем остаток баланса
        
        return PurchaseResult.Success;
    }

    public void ReturnChange()
    {
        var change = _coin.change();
        _display.showChange(change);
    }

    public void CancelTransaction()
    {
        var change = _coin.change();
        _display.showChange(change);
        _display.showMessage("Операция отменена");
    }

    // Админ методы остаются без изменений
    public void AddNewProduct(string name, decimal price, ushort count)
    {
        var product = new Product(name, price, count);
        _product.addNewProduct(product);
        _display.showMessage($"Товар '{name}' добавлен");
    }

    public void RestockProduct(string name, ushort count)
    {
        var product = _product.getProduct(name);
        if (product != null)
        {
            product.count += count;
            _display.showMessage($"Товар '{name}' пополнен на {count} шт.");
        }
        else
        {
            _display.showEror($"Товар '{name}' не найден");
        }
    }

    public void CollectMoney()
    {
        decimal collected = _coin.getCollectedMoney();
        _coin.collectMoney(); // Этот вызов обнуляет collectedMoney
        _display.showMessage($"Собрано денег: {collected} руб.");
    }

    public void ShowStatistics()
    {
        var products = _product.getAllProducts();
        int totalItems = products.Values.Sum(p => p.count);
        int availableProducts = products.Values.Count(p => p.count > 0);
        decimal totalValue = products.Values.Sum(p => p.price * p.count);
        
        _display.showMessage("СТАТИСТИКА АВТОМАТА:");
        _display.showMessage($"Всего товаров: {products.Count}");
        _display.showMessage($"Доступно: {availableProducts}");
        _display.showMessage($"Общее количество: {totalItems} шт.");
        _display.showMessage($"Стоимость запасов: {totalValue} руб.");
        _display.showMessage($"Собрано денег: {_coin.getCollectedMoney()} руб.");
    }

    public void ShowAdminMenu()
    {
        _display.showAdmin();
    }
}

