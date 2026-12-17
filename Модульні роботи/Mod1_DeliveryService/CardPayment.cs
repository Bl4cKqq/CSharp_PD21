using System;

namespace DeliveryServiceApp
{
    public class CardPayment : IPaymentMethod
    {
        public string MethodName => "Картка";

        public void Pay(double amount)
        {
            Console.WriteLine($"[Оплата] Списано {amount:F2} грн з банківської картки.");
        }
    }
}
