namespace assignment_08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q 01 
            //a- abstraction is the process of hiding the implementation details and showing only the functionality to the user. 
            //b- because it allows us to create abstract classes and interfaces that define a common set of methods and properties that can be implemented by multiple classes
            #endregion

            #region Q 02
            /*
             a-
               -Abstract Class: Cannot be instantiated directly with new, and can hold fields, properties, constructors, and implemented code.
               -Interface: Cannot hold any implementation code, and can only define method signatures and properties.
             b- when I want to define a contract of common behavior for unrelated classes can implement.
             c- NO, class does not support multiple inheritance, but it can implement multiple interfaces
             */
            #endregion

            #region run the program
            DeliveryCenter deliveryCenter = new DeliveryCenter("Main Center");
            StandardShipment standardShipment = new StandardShipment("STD123", "Standard Package", 2.5m, 50m, new DeliveryAddress("123 Main St", "Cairo", 10));
            ExpressShipment expressShipment = new ExpressShipment("EXP456", "Express Package", 1.5m, 100m, new DeliveryAddress("456 Oak Ave", "Alexandria", 20), 10m);
            InternationalShipment internationalShipment = new InternationalShipment("INT789", "International Package", 3.0m, 150m, new DeliveryAddress("789 Elm St", "Giza", 30), "USA", 20m);
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);

            Console.WriteLine("Main Center");
            Console.WriteLine("---------------------------------------");

            deliveryCenter.PrintAllShipments();
            Console.WriteLine("---------------------------------------");

            DeliveryReport report = new DeliveryReport();

            Console.WriteLine("Tracking Status");
            Console.WriteLine();
            report.PrintShipment(standardShipment);
            report.PrintShipment(expressShipment);
            report.PrintShipment(internationalShipment);

            Console.WriteLine();

            Console.WriteLine("Insurance");
            Console.WriteLine();
            report.PrintInsurance(standardShipment);
            report.PrintInsurance(expressShipment);
            report.PrintInsurance(internationalShipment);

            Console.WriteLine("");
            ITrackable[] trackable = { standardShipment, expressShipment, internationalShipment };
            Console.WriteLine("Tracking Status");
            Console.WriteLine();
            foreach (ITrackable i in trackable)
            {
                Console.WriteLine(i.GetTrackingStatus());
              
            }
            IInsurable[] insurable = { standardShipment, expressShipment, internationalShipment };
            Console.WriteLine("Insurance");
            Console.WriteLine();
            foreach (IInsurable j in insurable)
            {
                j.CalculateInsurance();
               
            }
            #endregion

        }

    }

}
