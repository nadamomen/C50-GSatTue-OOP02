using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class ExpressShipment : Shipment
    {
        decimal extraFee;

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value >= 0) extraFee = value;
            }
        }
        public override double EstimatedCost
        {
            get
            {
                return (double)(_DeliveryFee + extraFee) + (_Weight * 5);
            }
        }

        public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination,decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"extraFee : {extraFee}\n");
        }

    }
}
