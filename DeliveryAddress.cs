using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session01
{
    internal struct DeliveryAddress
    {
        public string City { get; set; }
        public int Street { get; set; }
        public int BuildingNumber { get; set; }
        public DeliveryAddress(string City, int Street, int BuildingNumber)
        {
            this.City = City;
            this.Street = Street;
            this.BuildingNumber = BuildingNumber;
        }
        public string GetFullAddress()
        {
            return $"City: {City}, Street: {Street}, Building number: {BuildingNumber}";
        }

    }
}
