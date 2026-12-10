/*
Part 01

Q1a. A class is a reference type. Copying its variable shares the same object.
     A struct is a value type. Copying it gives you a separate value.
Q1b. Classes let us reuse common code with inheritance and share objects.
     This helps when the application has many related types.

Q2a. Shipment is the parent class.
Q2b. ExpressShipment is the child class.
Q2c. ExpressShipment gets TrackingCode from Shipment.
Q2d. Shared code goes in the parent, so we can fix it in one place.
*/

namespace Assignment_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();
            string? centerName = ReadText("Enter Delivery Center Name: ");
            if (centerName == null)
            {
                return;
            }

            center.CenterName = centerName;

            string[] shipmentTypes = { "Standard", "Express", "International" };
            foreach (string shipmentType in shipmentTypes)
            {
                Console.WriteLine();
                Console.WriteLine($"--- Enter {shipmentType} Shipment Data ---");
                Shipment? shipment = ReadShipment(shipmentType);
                if (shipment == null)
                {
                    return;
                }

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment Added Successfully.");
                }
            }

            Console.WriteLine();
            Console.WriteLine($"--- Delivery Center: {center.CenterName} ---");
            center.PrintAllShipments();

            Console.Write("Enter Tracking Code to Search: ");
            string? searchCode = Console.ReadLine();
            if (searchCode == null)
            {
                return;
            }

            Shipment? found = center[searchCode.Trim()];
            if (found == null)
            {
                Console.WriteLine("Shipment not found.");
            }
            else
            {
                Console.WriteLine("Shipment found.");
                found.PrintShipment();
            }

            Console.WriteLine();
            Console.Write("Enter Tracking Code to Remove: ");
            string? removeCode = Console.ReadLine();
            if (removeCode == null)
            {
                return;
            }

            if (center.RemoveShipment(removeCode.Trim()))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine();
            Console.WriteLine("--- Remaining Shipments ---");
            center.PrintAllShipments();
            ShowAddressCopy();
        }

        static Shipment? ReadShipment(string shipmentType)
        {
            string? trackingCode = ReadText("Tracking Code: ");
            if (trackingCode == null)
            {
                return null;
            }

            string? description = ReadText("Description: ");
            if (description == null)
            {
                return null;
            }

            decimal? weight = ReadWeight();
            if (weight == null)
            {
                return null;
            }

            decimal? deliveryFee = ReadFee("Delivery Fee: ", weight.Value);
            if (deliveryFee == null)
            {
                return null;
            }

            DeliveryAddress? destination = ReadAddress();
            if (destination == null)
            {
                return null;
            }

            switch (shipmentType)
            {
                case "Standard":
                    return new StandardShipment(trackingCode, description, weight.Value,
                                                deliveryFee.Value, destination.Value);

                case "Express":
                    decimal? extraFee = ReadFee("Extra Fee: ", weight.Value, deliveryFee.Value, true);
                    if (extraFee == null)
                    {
                        return null;
                    }

                    return new ExpressShipment(trackingCode, description, weight.Value,
                                               deliveryFee.Value, destination.Value, extraFee.Value);

                case "International":
                    string? country = ReadText("Destination Country: ");
                    if (country == null)
                    {
                        return null;
                    }

                    decimal? customsFee = ReadFee("Customs Fee: ", weight.Value, deliveryFee.Value, true);
                    if (customsFee == null)
                    {
                        return null;
                    }

                    return new InternationalShipment(trackingCode, description, weight.Value,
                                                     deliveryFee.Value, destination.Value, country,
                                                     customsFee.Value);

                default:
                    return null;
            }
        }

        static DeliveryAddress? ReadAddress()
        {
            string? city = ReadText("City: ");
            if (city == null)
            {
                return null;
            }

            string? street = ReadText("Street: ");
            if (street == null)
            {
                return null;
            }

            while (true)
            {
                Console.Write("Building Number: ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }

                if (int.TryParse(input, out int buildingNumber))
                {
                    return new DeliveryAddress(city, street, buildingNumber);
                }

                Console.WriteLine("Enter a whole building number.");
            }
        }

        static string? ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Enter a value.");
            }
        }

        static decimal? ReadWeight()
        {
            while (true)
            {
                Console.Write("Weight: ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }

                if (decimal.TryParse(input, out decimal value) && Shipment.CanCalculateCost(value, 0m))
                {
                    return value;
                }

                Console.WriteLine("Enter a valid weight greater than 0.");
            }
        }

        static decimal? ReadFee(string prompt, decimal weight, decimal baseFee = 0m, bool allowZero = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }

                if (decimal.TryParse(input, out decimal value)
                    && (allowZero || value > 0)
                    && Shipment.CanCalculateCost(weight, baseFee, value))
                {
                    return value;
                }

                if (allowZero)
                {
                    Console.WriteLine("Enter a valid fee of 0 or more.");
                }
                else
                {
                    Console.WriteLine("Enter a valid fee greater than 0.");
                }
            }
        }

        static void ShowAddressCopy()
        {
            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;
            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
        }
    }
}
