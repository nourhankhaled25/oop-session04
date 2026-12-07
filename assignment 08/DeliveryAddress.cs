using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal struct DeliveryAddress
    {
        private string street;
        private string city;
        private int BuildingNumber;
        public DeliveryAddress(string street, string city, int buildingNumber)
        {
            this.street = street;
            this.city = city;
            this.BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return $"{street}, {city}, {BuildingNumber}";
        }


       
    }
}
