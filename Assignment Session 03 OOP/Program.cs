using Assignment_Session_03_OOP.From_Previous_Assignment;
using Assignment_Session_03_OOP.Helpers;
using Assignment_Session_03_OOP.Relations;
using Assignment_Session_03_OOP.Shipment_Types;

namespace Assignment_Session_03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            #region Q1

            // a) Overloading: Methods with The Same Name and in The Same Class but Differnet in (Type or number or Order) of Parameters 
            //    Overriding: The Child Class Whose Override a virtual Method from Parent and change in its Behavior
            //
            // b) Static Binding: the compiler decides which method to call at compile time, based on the reference type
            //    Dynamic Binding: the CLR decides at run time, based on the actual object in memory.

            #endregion

            #region Q2

            // a) A sealed class can't be inherited. It stops the inheritance chain 
            //
            // b) Sealed class: no class can inherit from it at all
            //    Sealed method: only stops overriding that method again, the class itself can still be inherited
            //
            // c) No, A sealed method can't be overridden because its behavior is locked on purpose
            //    Also sealed is always used together with override

            #endregion

            #endregion

            #region Pracrical Question


            Driver driver = new Driver(1, "Mohamed Eslam", "12546");

            DelivaryCenter delivaryCenter = new DelivaryCenter();
            delivaryCenter.CenterName = "Cairo Center";

            delivaryCenter.Driver = driver;

            StandardShipment standardShipment = new StandardShipment(
                "A01", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir", 10));

            ExpressShipment expressShipment = new ExpressShipment(
                "A02", "Phone", 2, 60, new DeliveryAddress("Giza", "Dukki", 5), 30);

            InternationalShipment internationalShipment = new InternationalShipment(
                "A03", "Airpods", 8, 120, new DeliveryAddress("Berlin", "St", 7), "Germany", 100);

            delivaryCenter.AddShipment(standardShipment);
            delivaryCenter.AddShipment(expressShipment);
            delivaryCenter.AddShipment(internationalShipment);

            delivaryCenter.PrintAllShipments();

            Console.WriteLine();
            Console.WriteLine("-------------------------------------- Printing Using PrintAllShipments --------------------------------------");
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            Console.WriteLine();
            Console.WriteLine("=======================================================================================");


            Console.WriteLine();
            Console.WriteLine($"Weight Before Update: {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5);
            Console.WriteLine($"Weight After Update [1st Version]: {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5, 0.5m);          
            Console.WriteLine($"Weight After Update [2nd Version]: {standardShipment.Weight} KG");
            Console.WriteLine();
            Console.WriteLine("=======================================================================================");

            Console.WriteLine();
            
            Shipment[] shipments = { standardShipment, expressShipment, internationalShipment };
            Console.WriteLine("-------------------------------------- Printing Using Shipment Array --------------------------------------");
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
            }
            Console.WriteLine();
            Console.WriteLine("=======================================================================================");

            // Sealed classes and methods 

            // 1) CompletedShipment is sealed, so no class can inherit from it
            // 2) GenerateCustomsReport() is sealed in PriorityInternationalShipment, so it can't be overridden again
            
            #endregion

        }
    }
}
