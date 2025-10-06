namespace ConsoleApp.Services;

public interface IProduct
{
    //получаем информацию о товаре
    Dictionary<string ,Product> getAllProducts();
    
    // админ добавляет  новый товар
    void addNewProduct(Product product);
    
    //админ пополняет продукт
    void restockProduct(string name ,ushort count);
    
    Product getProduct(string name);
    
    void updateProductСount(string name, ushort newCount);
    
    
    
    
    
    
}