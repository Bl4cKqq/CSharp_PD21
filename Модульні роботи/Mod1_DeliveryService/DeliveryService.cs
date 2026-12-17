using System;
using System.Collections.Generic;

namespace DeliveryServiceApp
{
    public class DeliveryService
    {
        private readonly List<Transport> _fleet = new List<Transport>();
        private readonly List<Order> _activeOrders = new List<Order>();
        private readonly List<Order> _historyOrders = new List<Order>();

        public void AddTransport(Transport transport)
        {
            _fleet.Add(transport);
            Console.WriteLine($"[+] Додано транспорт: {transport}");
        }

        public void ShowAvailableTransportsAndCosts(Order order)
        {
            Console.WriteLine($"\n--- Розрахунок вартості для: {order} ---");
            bool anyFound = false;

            foreach (var transport in _fleet)
            {
                if (transport.CanTake(order))
                {
                    double cost = transport.CalculateCost(order);
                    string availability = transport.IsBusy ? "[ЗАРАЗ ЗАЙНЯТИЙ]" : "[ВІЛЬНИЙ]";
                    Console.WriteLine($" -> {transport.Name} {availability}: {cost:F2} грн");
                    anyFound = true;
                }
                else
                {
                    Console.WriteLine($" -> {transport.Name}: НЕ ПІДХОДИТЬ за габаритами/відстанню.");
                }
            }

            if (!anyFound)
            {
                Console.WriteLine("Жоден транспорт у парку не може взяти це замовлення за параметрами.");
            }
        }

        public bool AssignOrder(Order order, Transport transport)
        {
            Console.WriteLine($"\n[Призначення] Спроба призначити Замовлення #{order.Id} на \"{transport.Name}\"...");

            if (_activeOrders.Contains(order) || order.IsDelivered)
            {
                Console.WriteLine(" [Помилка] Це замовлення вже в роботі або вже доставлене!");
                return false;
            }

            if (transport.IsBusy)
            {
                Console.WriteLine($" [Відмова] Транспорт \"{transport.Name}\" зараз зайнятий іншим замовленням!");
                return false;
            }

            if (!transport.CanTake(order))
            {
                Console.WriteLine($" [Відмова] Транспорт \"{transport.Name}\" не проходить за обмеженнями (вага або відстань)!");
                return false;
            }

            transport.IsBusy = true;
            order.AssignedTransport = transport;
            order.FinalCost = transport.CalculateCost(order);
            _activeOrders.Add(order);

            Console.WriteLine($" [Успіх] Замовлення #{order.Id} призначено на \"{transport.Name}\". До сплати: {order.FinalCost:F2} грн.");
            return true;
        }

        public bool DeliverOrder(Order order, IPaymentMethod paymentMethod)
        {
            Console.WriteLine($"\n[Доставка] Спроба завершити доставку Замовлення #{order.Id}...");

            if (!_activeOrders.Contains(order) || order.AssignedTransport == null)
            {
                Console.WriteLine($" [Помилка] Замовлення #{order.Id} не знайдено серед активних!");
                return false;
            }

            paymentMethod.Pay(order.FinalCost);

            Transport transport = order.AssignedTransport;
            transport.IsBusy = false;

            order.IsDelivered = true;
            order.PaymentMethodUsed = paymentMethod.MethodName;
            _activeOrders.Remove(order);
            _historyOrders.Add(order);

            Console.WriteLine($" [Успіх] Замовлення #{order.Id} доставлено! Транспорт \"{transport.Name}\" знову вільний.");
            return true;
        }

        public void PrintStatus()
        {
            Console.WriteLine("\n=======================================================");
            Console.WriteLine("                 СТАН СЛУЖБИ ДОСТАВКИ                  ");
            Console.WriteLine("=======================================================");

            Console.WriteLine("АКТИВНІ ЗАМОВЛЕННЯ:");
            if (_activeOrders.Count == 0)
            {
                Console.WriteLine(" (немає активних замовлень)");
            }
            else
            {
                foreach (var o in _activeOrders)
                {
                    string transportName = o.AssignedTransport?.Name ?? "Невідомо";
                    Console.WriteLine($" * {o} | Виконує: {transportName} | Вартість: {o.FinalCost:F2} грн");
                }
            }

            Console.WriteLine("\nІСТОРІЯ ДОСТАВОК:");
            if (_historyOrders.Count == 0)
            {
                Console.WriteLine(" (історія порожня)");
            }
            else
            {
                foreach (var o in _historyOrders)
                {
                    string transportName = o.AssignedTransport?.Name ?? "Невідомо";
                    Console.WriteLine($" * {o} | Доставив: {transportName} | Сплачено: {o.FinalCost:F2} грн ({o.PaymentMethodUsed})");
                }
            }

            Console.WriteLine("\nСТАН АВТОПАРКУ:");
            foreach (var t in _fleet)
            {
                Console.WriteLine($" - {t}");
            }
            Console.WriteLine("=======================================================\n");
        }
    }
}
