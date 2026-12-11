using Assignment_Session_03_OOP.From_Previous_Assignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_03_OOP.Shipment_Types
{
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
            : base(trackingcode, description, weight, deliveryfee, destination)
        {
        }
    }
}
