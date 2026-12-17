namespace DeliveryServiceApp
{
    public class Truck : Transport
    {
        public Truck(string name, double maxWeight) : base(name, maxWeight) { }

        public override double CalculateCost(Order order)
        {
            return 200.0 + (15.0 * order.Distance) + (0.5 * order.Weight);
        }
    }
}
