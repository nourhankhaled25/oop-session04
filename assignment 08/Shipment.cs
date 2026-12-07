using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal abstract  class Shipment
    {
            private string trackingCode;
            private string description;
            private decimal weight;
            private decimal deliveryFee;
            private DeliveryAddress destination;

            #region Properties
            public string TrackingCode
            {
                get { return trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        trackingCode = value;
                }
            }

            public string Description
            {
                get { return description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }
            }

            public decimal Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                private set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            public DeliveryAddress Destination
            {
                get { return destination; }
                set { destination = value; }
            }

            public abstract decimal EstimatedCost { get; }

        #endregion

        #region Constructors
        public Shipment(string trackingCode)
            {
                TrackingCode = trackingCode;
                Description = "Unknown";
                Weight = 1;
                DeliveryFee = 50;
                Destination = new DeliveryAddress("Unknown", "Unknown", 0);
            }

            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }
            #endregion

            #region Methods
            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                {
                    DeliveryFee = newFee;
                }
            }

            public abstract void PrintShipment();
            
            public decimal WeightUpdated(decimal newWeight)
            {
                if (newWeight > 0)
                {
                    Weight = newWeight;
                }
                return Weight;
            }

            public decimal WeightUpdated(int extraPacking)
            {
                if (extraPacking > 0)
                {
                    Weight += extraPacking;
                }
                return Weight;
            }
            #endregion
    }
}
