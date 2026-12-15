using System;

namespace SmartDelivery
{
    public class DeliveryCenter
    {
        private readonly Shipment[] shipments = new Shipment[20];
        private int count;

        public string CenterName { get; set; }
        // Aggregation: Driver can exist independently of this center.
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = string.IsNullOrWhiteSpace(centerName) ? "Unnamed Center" : centerName;
            count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return shipments[index];
                return null;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < count; i++)
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count >= shipments.Length)
                return false;

            // Prevent duplicate tracking codes.
            if (this[shipment.TrackingCode] != null)
                return false;

            shipments[count++] = shipment;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                        shipments[j] = shipments[j + 1];

                    shipments[count - 1] = null;
                    count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("\\n==========================================");
            Console.WriteLine($"Delivery Center: {CenterName}");
            if (Driver != null)
                Console.WriteLine($"Driver: {Driver.FullName}");
            Console.WriteLine("==========================================");

            for (int i = 0; i < count; i++)
            {
                // Dynamic binding: invokes the runtime object's override.
                shipments[i].PrintShipment();
                Console.WriteLine("------------------------------------------");
            }
        }
    }
}
