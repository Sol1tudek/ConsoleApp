namespace ConsoleApp.Services;

public interface IDisplay
{
    
    //показывать товарчик
    void showProducts(IEnumerable<Product> products);
    
    //показывать баланс
    void showBalance(decimal balance);
    
    void showMessage(string message);
    
    void showWelcomeMessage();
    
    void showEror(string error);
    
    void showChange(Dictionary<Coin,int> change);

    void showAdmin();
    

}