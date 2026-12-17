namespace DeliveryServiceApp
{
    public class Order
    {
        public int Id { get; }
        public string Description { get; }
        public double Weight { get; }
        public double Distance { get; }

        public Transport? AssignedTransport { get; set; }
        public bool IsDelivered { get; set; }
        public double FinalCost { get; set; }
        public string? PaymentMethodUsed { get; set; }

        public Order(int id, string description, double weight, double distance)
        {
            Id = id;
            Description = description;
            Weight = weight;
            Distance = distance;
        }

        public override string ToString()
        {
            return $"Замовлення #{Id} (\"{Description}\", вага: {Weight} кг, відстань: {Distance} км)";
        }
    }
}
