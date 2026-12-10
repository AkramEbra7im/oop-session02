namespace Assignment_6
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        protected override void PrintDetails()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintDetails();
        }
    }
}
