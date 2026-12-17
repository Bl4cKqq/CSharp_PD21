namespace DeliveryServiceApp
{
    public interface IPaymentMethod
    {
        string MethodName { get; }
        void Pay(double amount);
    }
}
