namespace DeliveryServiceApp
{
    public abstract class Transport
    {
        public string Name { get; }
        public double MaxWeight { get; }
        public bool IsBusy { get; set; }

        protected Transport(string name, double maxWeight)
        {
            Name = name;
            MaxWeight = maxWeight;
            IsBusy = false;
        }

        public virtual bool CanTake(Order order)
        {
            return order.Weight <= MaxWeight;
        }

        public abstract double CalculateCost(Order order);

        public override string ToString()
        {
            string status = IsBusy ? "Зайнятий" : "Вільний";
            return $"{Name} (Макс. вага: {MaxWeight} кг, Статус: {status})";
        }
    }
}
