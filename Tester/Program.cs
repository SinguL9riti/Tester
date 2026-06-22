using System;
using System.Collections.Generic;
using System.Linq;

namespace Tester
{
  

    //  Интерфейс для работы с данными (уровень абстракции)
    public interface IProductRepository
    {
        Product GetById(int id);
        IEnumerable<Product> GetAll();
    }

    //  Главный класс программы
    class Program
    {
        static void Main(string[] args)
        {
            // Создаем конкретную реализацию зависимости
            IProductRepository repository = new FakeProductRepository();

            // Внедряем зависимость в сервис
            OrderService orderService = new OrderService(repository);

            // Работаем с программой
            Console.WriteLine("Добро пожаловать в наш магазин!");
            orderService.PlaceOrder(1, 1); // Покупаем ноутбук
            orderService.PlaceOrder(2, 3); // Покупаем 3 мышки
            orderService.PlaceOrder(99, 1); // Попытка купить несуществующий товар

            Console.ReadKey();
        }
    }
}