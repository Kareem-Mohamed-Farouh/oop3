using System;

namespace SmartDelivery
{
    // Sealed class: no class can inherit from CompletedShipment.
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\\nCompleted Shipment");
            base.PrintShipment();
        }
    }
}
