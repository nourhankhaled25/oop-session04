using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
            private decimal ExtraFee;
            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            public decimal extraFee
            {
                set
                {
                    if (ExtraFee <= 0)

                        ExtraFee = value;
                }
                get { return ExtraFee; }
            }

            public override decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + (Weight * 5) + ExtraFee;
                }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine();
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight} KG");
                Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
                Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
            }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode}: is Ready";
        }

        public decimal CalculateInsurance()
        {
            Console.WriteLine($"Express Shipment Insurance: {EstimatedCost * 0.08m:F2} EGP");
            return EstimatedCost * 0.08m;

        }
    }
}
