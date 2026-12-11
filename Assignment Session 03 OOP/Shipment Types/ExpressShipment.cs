using Assignment_Session_03_OOP.From_Previous_Assignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_03_OOP.Shipment_Types
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get => extraFee;
            set
            {
                if (value < 0) 
                    throw new ArgumentException("Extra Fee must be >= 0");
                extraFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (5 * Weight) + ExtraFee;

        public ExpressShipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, decimal extrafee)
            : base(trackingcode, description, weight, deliveryfee, destination)
        {
            ExtraFee = extrafee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("\n------------------------------- Express Shipment ------------------------\n");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }
    }
}
