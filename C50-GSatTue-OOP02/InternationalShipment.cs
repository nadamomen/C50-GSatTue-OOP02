using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class InternationalShipment : Shipment
    {
        string destinationCountry;
        decimal customsFee;
        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0) customsFee = value;
            }
        }
        public override double EstimatedCost
        {
            get
            {
                return (double)(_DeliveryFee + customsFee) + (_Weight * 5);
            }
        }
        public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination,string destinationCountry1 , decimal customFee1) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry1;
            CustomsFee = customFee1;
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {destinationCountry} \n customsFee: {customsFee}\n");
        }


    }
}
