using System;

namespace DeliveryServiceApp
{
    public class CashPayment : IPaymentMethod
    {
        public string MethodName => "Готівка";

        public void Pay(double amount)
        {
            Console.WriteLine($"[Оплата] Отримано {amount:F2} грн готівкою кур'єру.");
        }
    }
}
