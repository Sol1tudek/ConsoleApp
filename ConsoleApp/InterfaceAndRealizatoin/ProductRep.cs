namespace ConsoleApp.Services;

public class ProductRep : IProduct
{
    private readonly Dictionary<string, Product> _products;

    public ProductRep()
    {
        _products = new Dictionary<string, Product>
        {
            ["cola"] = new Product("cola", 100, 10),
            ["pepsi"] = new Product("pepsi", 150, 8),
            ["snickers"] = new Product("snickers",50, 15)
        };
    }

    public Dictionary<string, Product> getAllProducts() => new(_products);
    
    public void addNewProduct(Product product)
    {
        if (product == null) throw new ArgumentNullException(nameof(product));
        if (string.IsNullOrWhiteSpace(product.name)) throw new ArgumentException("Product code is required");
        
        _products[product.name] = product;
    }

    public void restockProduct(string name, ushort count)
    {
        if (_products.ContainsKey(name))
        {
            _products[name].count += count;
        }
    }

    public Product getProduct(string name) => _products.GetValueOrDefault(name);
    public void updateProductСount(string name, ushort newCount)
    {
        if (_products.ContainsKey(name))
        {
            _products[name].count = (ushort)newCount; // Устанавливаем новое значение
        }
    }
    
}