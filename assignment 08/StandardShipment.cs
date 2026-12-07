using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
       public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
             : base(trackingCode, description, weight, deliveryFee, destination)
       {
       }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment ");
            Console.WriteLine("");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP"); 
        }

        
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode}: has been Delivered";
        }

        public decimal CalculateInsurance()
        {
            Console.WriteLine($"Standard Shipment Insurance: {EstimatedCost * 0.05m:F2} EGP");
            return EstimatedCost * 0.05m;

        }
    }
}
