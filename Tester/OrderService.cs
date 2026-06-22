//  Класс логики (Сервис), который ЗАВИСИТ от интерфейса IProductRepository
using Tester;

public class OrderService
{
    private readonly IProductRepository _repository;

    // Зависимость передается через конструктор (Dependency Injection)
    public OrderService(IProductRepository repository)
    {
        _repository = repository;
    }

    public void PlaceOrder(int productId, int quantity)
    {
        var product = _repository.GetById(productId);

        if (product == null)
        {
            Console.WriteLine("Ошибка: Товар не найден!");
            return;
        }

        decimal total = product.Price * quantity;
        Console.WriteLine($"--- Заказ оформлен ---");
        Console.WriteLine($"Товар: {product.Name}");
        Console.WriteLine($"Количество: {quantity}");
        Console.WriteLine($"Итого к оплате: {total:C}");
        Console.WriteLine("----------------------");
    }
}