namespace DeliveryServiceApp
{
    public class Car : Transport
    {
        public Car(string name, double maxWeight) : base(name, maxWeight) { }

        public override double CalculateCost(Order order)
        {
            return 50.0 + (8.0 * order.Distance) + (1.0 * order.Weight);
        }
    }
}
