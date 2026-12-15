
using System;

namespace SmartDelivery
{
    internal class Program
    {
        private static string ReadRequired(string prompt)
        {
            string value;
            do
            {
                Console.Write(prompt);
                value = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(value));

            return value.Trim();
        }

        private static decimal ReadPositiveDecimal(string prompt)
        {
            decimal value;
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out value) && value > 0)
                    return value;
                Console.WriteLine("Enter a number greater than zero.");
            }
        }

        private static decimal ReadNonNegativeDecimal(string prompt)
        {
            decimal value;
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out value) && value >= 0)
                    return value;
                Console.WriteLine("Enter zero or a positive number.");
            }
        }

        private static int ReadNonNegativeInt(string prompt)
        {
            int value;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out value) && value >= 0)
                    return value;
                Console.WriteLine("Enter a non-negative integer.");
            }
        }

        private static DeliveryAddress ReadAddress()
        {
            string city = ReadRequired("City: ");
            string street = ReadRequired("Street: ");
            int building = ReadNonNegativeInt("Building Number: ");
            return new DeliveryAddress(city, street, building);
        }

        private static StandardShipment CreateStandard()
        {
            Console.WriteLine("\\n--- Standard Shipment ---");
            string code = ReadRequired("Tracking Code: ");
            string desc = ReadRequired("Description: ");
            decimal weight = ReadPositiveDecimal("Weight (KG): ");
            decimal fee = ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress address = ReadAddress();
            return new StandardShipment(code, desc, weight, fee, address);
        }

        private static ExpressShipment CreateExpress()
        {
            Console.WriteLine("\\n--- Express Shipment ---");
            string code = ReadRequired("Tracking Code: ");
            string desc = ReadRequired("Description: ");
            decimal weight = ReadPositiveDecimal("Weight (KG): ");
            decimal fee = ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress address = ReadAddress();
            decimal extra = ReadNonNegativeDecimal("Extra Fee: ");
            return new ExpressShipment(code, desc, weight, fee, address, extra);
        }

        private static InternationalShipment CreateInternational()
        {
            Console.WriteLine("\\n--- International Shipment ---");
            string code = ReadRequired("Tracking Code: ");
            string desc = ReadRequired("Description: ");
            decimal weight = ReadPositiveDecimal("Weight (KG): ");
            decimal fee = ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress address = ReadAddress();
            string country = ReadRequired("Destination Country: ");
            decimal customs = ReadNonNegativeDecimal("Customs Fee: ");
            return new InternationalShipment(code, desc, weight, fee, address, country, customs);
        }

        private static void Main()
        {
            Console.WriteLine("SMART DELIVERY MANAGEMENT SYSTEM");

            Driver driver = new Driver(
                1,
                ReadRequired("Driver Full Name: "),
                ReadRequired("Driver Phone Number: "));

            DeliveryCenter center = new DeliveryCenter(
                ReadRequired("Delivery Center Name: "));
            center.Driver = driver;

            StandardShipment standard = CreateStandard();
            ExpressShipment express = CreateExpress();
            InternationalShipment international = CreateInternational();

            Console.WriteLine(center.AddShipment(standard)
                ? "Standard shipment added." : "Could not add standard shipment.");
            Console.WriteLine(center.AddShipment(express)
                ? "Express shipment added." : "Could not add express shipment.");
            Console.WriteLine(center.AddShipment(international)
                ? "International shipment added." : "Could not add international shipment.");

            // Print through the center (polymorphic dispatch).
            center.PrintAllShipments();

            Console.WriteLine("\\n--- DeliveryHelper calls ---");
            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            // Demonstrate both overloads.
            Console.WriteLine("\\n--- UpdateWeight Overloading ---");
            Console.WriteLine($"Original weight: {standard.Weight} KG");
            standard.UpdateWeight(5m);
            Console.WriteLine($"After UpdateWeight(5): {standard.Weight} KG");
            standard.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"After UpdateWeight(5, 0.5): {standard.Weight} KG");

            // Mixed array demonstrates runtime polymorphism.
            Shipment[] mixedShipments = { standard, express, international };
            Console.WriteLine("\\n--- Printing mixed Shipment[] ---");
            foreach (Shipment shipment in mixedShipments)
                shipment.PrintShipment();

            // Sealed class demonstration.
            CompletedShipment completed = new CompletedShipment(
                "SH004", "Documents", 1m, 40m,
                new DeliveryAddress("Cairo", "Tahrir", 4));
            completed.PrintShipment();

            // Sealed method demonstration.
            PriorityInternationalShipment priority =
                new PriorityInternationalShipment(
                    "SH005", "Medical Equipment", 4m, 100m,
                    new DeliveryAddress("Giza", "Main", 2),
                    "France", 50m);
            priority.GenerateCustomsReport();

            // Uncommenting this inheritance declaration would fail to compile:
            // class InvalidChild : CompletedShipment { }

            // A further subclass of PriorityInternationalShipment cannot override
            // GenerateCustomsReport(), because the override is sealed.

            Console.WriteLine("\\n--- Search by Tracking Code ---");
            string searchCode = ReadRequired("Tracking code to search: ");
            Shipment found = center[searchCode];
            if (found != null)
                found.PrintShipment();
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("\\n--- Remove Shipment ---");
            string removeCode = ReadRequired("Tracking code to remove: ");
            Console.WriteLine(center.RemoveShipment(removeCode)
                ? "Shipment Removed Successfully."
                : "Shipment not found.");

            Console.WriteLine("\\n--- Remaining Shipments ---");
            center.PrintAllShipments();
        }
    }
}
