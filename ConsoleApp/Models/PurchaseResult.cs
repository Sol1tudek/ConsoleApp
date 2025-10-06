namespace ConsoleApp;

public enum PurchaseResult
{
    Success,            // ✅ Покупка успешна
    ProductNotFound,    // ❌ Товар не найден
    OutOfStock,         // ❌ Товар закончился (это то, что вы ищете!)
    InsufficientFunds   // ❌ Недостаточно средств
}