using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal struct DeliveryAddress
    {
        public string City, Street;
        public int BuildingNumber;
        public DeliveryAddress(string City, string Street, int BuildingNumber)
        {
            this.City = City;
            this.Street = Street;
            this.BuildingNumber = BuildingNumber;
        }
        public string GetFullAddress()
        {
            return $" City: {City}\n Street: {Street}\n BuildingNumber {BuildingNumber}";
        }

    }
}

