namespace Assignment_6
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (CanCalculateCost(Weight, DeliveryFee, value))
                {
                    extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        protected override decimal Surcharge
        {
            get { return ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        protected override void PrintDetails()
        {
            Console.WriteLine("Express Shipment");
            base.PrintDetails();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }
}
