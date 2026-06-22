//  Реализация репозитория (имитация базы данных)
using Tester;

public class FakeProductRepository : IProductRepository
{
    private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Ноутбук", Price = 75000 },
            new Product { Id = 2, Name = "Мышь", Price = 1500 },
            new Product { Id = 3, Name = "Клавиатура", Price = 3000 }
        };

    public Product GetById(int id) => _products.FirstOrDefault(p => p.Id == id);
    public IEnumerable<Product> GetAll() => _products;
}