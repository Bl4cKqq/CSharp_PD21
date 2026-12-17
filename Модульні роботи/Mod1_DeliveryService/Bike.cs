namespace DeliveryServiceApp
{
    public class Bike : Transport
    {
        public double MaxDistance { get; } = 10.0;

        public Bike(string name, double maxWeight) : base(name, maxWeight) { }

        public override bool CanTake(Order order)
        {
            return base.CanTake(order) && order.Distance <= MaxDistance;
        }

        public override double CalculateCost(Order order)
        {
            return 20.0 + (5.0 * order.Distance);
        }
    }
}
