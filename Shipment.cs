namespace Assignment_6
{
    public class Shipment
    {
        private readonly string trackingCode;
        private string description = "Unknown";
        private decimal weight = 1m;
        private decimal deliveryFee = 50m;
        private DeliveryAddress destination;

        public string TrackingCode
        {
            get { return trackingCode; }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (CanCalculateCost(value, deliveryFee, Surcharge))
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0 && CanCalculateCost(weight, value, Surcharge))
                {
                    deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public virtual decimal EstimatedCost
        {
            get { return CalculateBaseCost(Weight, DeliveryFee); }
        }

        protected virtual decimal Surcharge
        {
            get { return 0m; }
        }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "Unknown" : trackingCode;
            Description = description;
            Destination = destination;

            if (deliveryFee > 0 && CanCalculateCost(weight, deliveryFee))
            {
                this.weight = weight;
                this.deliveryFee = deliveryFee;
            }
            else
            {
                if (CanCalculateCost(weight, this.deliveryFee))
                {
                    this.weight = weight;
                }

                if (deliveryFee > 0 && CanCalculateCost(this.weight, deliveryFee))
                {
                    this.deliveryFee = deliveryFee;
                }
            }
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            PrintDetails();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        protected virtual void PrintDetails()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }

        private static decimal CalculateBaseCost(decimal weight, decimal deliveryFee)
        {
            return deliveryFee + weight * 5m;
        }

        internal static bool CanCalculateCost(decimal weight, decimal deliveryFee, decimal surcharge = 0m)
        {
            if (weight <= 0 || deliveryFee < 0 || surcharge < 0)
            {
                return false;
            }

            try
            {
                _ = CalculateBaseCost(weight, deliveryFee) + surcharge;
                return true;
            }
            catch (OverflowException)
            {
                return false;
            }
        }
    }
}
