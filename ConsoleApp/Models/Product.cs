using ConsoleApp.Services;

namespace ConsoleApp;

public class Product
{

    private readonly Dictionary<string, Product> _products;
    
    public string name  { get; set; }
    public decimal price  { get; set; }
    public ushort count   { get; set; }
    
    

    public Product(string name, decimal price, ushort count)
    {
        this.name = name;
        this.price = price;
        this.count = count;
    }

    

    public override string ToString()
    {
        return name + ": " + price + " рублей; " + count + "шт."; 
    }

    

    
}