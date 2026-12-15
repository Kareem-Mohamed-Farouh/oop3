using System;

namespace SmartDelivery
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\\nStandard Shipment");
            base.PrintShipment();
        }
    }
}
