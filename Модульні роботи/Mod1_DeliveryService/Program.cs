using System;
using System.Text;

namespace DeliveryServiceApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            DeliveryService service = new DeliveryService();

            Console.WriteLine("=== КРОК 1: СТВОРЕННЯ ТРАНСПОРТУ ТА ЗАМОВЛЕНЬ ===");
            Transport bike = new Bike("Велосипед Glovo (до 15 кг, до 10 км)", 15);
            Transport car = new Car("Авто Renault Kangoo (до 200 кг)", 200);
            Transport truck = new Truck("Вантажівка MAN (до 3000 кг)", 3000);

            service.AddTransport(bike);
            service.AddTransport(car);
            service.AddTransport(truck);

            Order order1 = new Order(101, "Піца та документи", 3, 5);
            Order order2 = new Order(102, "Ноутбук у передмістя", 4, 18);
            Order order3 = new Order(103, "Мішки з борошном", 80, 8);
            Order order4 = new Order(104, "Промислова піч", 850, 40);
            Order order5 = new Order(105, "Морський контейнер", 5000, 100);

            Console.WriteLine("\n=== КРОК 2: ПЕРЕВІРКА ВАРТОСТІ ДОСТАВКИ ДЛЯ ЗАМОВЛЕНЬ ===");
            service.ShowAvailableTransportsAndCosts(order1);
            service.ShowAvailableTransportsAndCosts(order2);
            service.ShowAvailableTransportsAndCosts(order3);
            service.ShowAvailableTransportsAndCosts(order4);
            service.ShowAvailableTransportsAndCosts(order5);

            Console.WriteLine("\n=== КРОК 3: ПРИЗНАЧЕННЯ ЗАМОВЛЕНЬ ===");
            service.AssignOrder(order1, bike);
            service.AssignOrder(order2, bike);
            service.AssignOrder(order4, car);
            service.AssignOrder(order2, car);
            service.AssignOrder(order4, truck);

            service.PrintStatus();

            Console.WriteLine("=== КРОК 4: ДОСТАВКА ТА ОПЛАТА ===");
            IPaymentMethod card = new CardPayment();
            IPaymentMethod cash = new CashPayment();

            service.DeliverOrder(order1, card);
            service.DeliverOrder(order2, cash);

            Order orderDistanceTest = new Order(106, "Книга в сусіднє місто", 1, 15);
            service.AssignOrder(orderDistanceTest, bike);

            service.AssignOrder(order3, car);

            Console.WriteLine("\n=== КРОК 5: ФІНАЛЬНИЙ СТАН СИСТЕМИ ===");
            service.PrintStatus();
        }
    }
}
