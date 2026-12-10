namespace assignment_OOP_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //a)
            // class is reference type , stored in the heap memory, support inheritance and polymorphism, provide parameterless constructor by default.
            // struct is value type, stored in the stack memory, does not support inheritance, does not provide parameterless constructor by default.
            //b)
            // because class can be null and support inheritance.
            #endregion
            #region Question 2
            //a)Shipment
            //b)ExpressShipment
            //c)TrackingCode
            //d) for consistency you only define the member/method once and if you want to do changes you can simply override it
            #endregion
            #region Part02

            //Console.Write("Enter delivery center name: ");
            //string centerName = Console.ReadLine();

            //DeliveryCenter center = new DeliveryCenter();
            //center.CenterName = centerName;

            //Console.WriteLine("\n--- Standard Shipment ---");

            //Console.Write("Tracking Code: ");
            //string standardTracking = Console.ReadLine();

            //Console.Write("Description: ");
            //string standardDescription = Console.ReadLine();

            //Console.Write("Weight: ");
            //decimal standardWeight = decimal.Parse(Console.ReadLine());

            //Console.Write("Delivery Fee: ");
            //decimal standardFee = decimal.Parse(Console.ReadLine());

            //DeliveryAddress standardAddress = ReadAddress();

            //StandardShipment standard = new StandardShipment(
            //    standardTracking,
            //    standardDescription,
            //    standardWeight,
            //    standardFee,
            //    standardAddress
            //);

            //Console.WriteLine("\n--- Express Shipment ---");

            //Console.Write("Tracking Code: ");
            //string expressTracking = Console.ReadLine();

            //Console.Write("Description: ");
            //string expressDescription = Console.ReadLine();

            //Console.Write("Weight: ");
            //decimal expressWeight = decimal.Parse(Console.ReadLine());

            //Console.Write("Delivery Fee: ");
            //decimal expressFee = decimal.Parse(Console.ReadLine());

            //DeliveryAddress expressAddress = ReadAddress();

            //Console.Write("Extra Fee: ");
            //decimal extraFee = decimal.Parse(Console.ReadLine());

            //ExpressShipment express = new ExpressShipment(
            //    expressTracking,
            //    expressDescription,
            //    expressWeight,
            //    expressFee,
            //    expressAddress,
            //    extraFee
            //);

            //Console.WriteLine("\n--- International Shipment ---");

            //Console.Write("Tracking Code: ");
            //string internationalTracking = Console.ReadLine();

            //Console.Write("Description: ");
            //string internationalDescription = Console.ReadLine();

            //Console.Write("Weight: ");
            //decimal internationalWeight = decimal.Parse(Console.ReadLine());

            //Console.Write("Delivery Fee: ");
            //decimal internationalFee = decimal.Parse(Console.ReadLine());

            //DeliveryAddress internationalAddress = ReadAddress();

            //Console.Write("Destination Country: ");
            //string country = Console.ReadLine();

            //Console.Write("Customs Fee: ");
            //decimal customsFee = decimal.Parse(Console.ReadLine());

            //InternationalShipment international =
            //    new InternationalShipment(
            //        internationalTracking,
            //        internationalDescription,
            //        internationalWeight,
            //        internationalFee,
            //        internationalAddress,
            //        country,
            //        customsFee
            //    );

            //center.AddShipment(standard);
            //center.AddShipment(express);
            //center.AddShipment(international);

            //Console.WriteLine("\n========== ALL SHIPMENTS ==========");
            //center.PrintAllShipments();

            //Console.Write("\nEnter tracking code to search: ");
            //string searchCode = Console.ReadLine();

            //Shipment foundShipment = center[searchCode];

            //if (foundShipment != null)
            //{
            //    Console.WriteLine("\nShipment Found!");
            //    Console.WriteLine($"Tracking Code: {foundShipment.TrackingCode}");
            //    Console.WriteLine($"Description: {foundShipment.Description}");
            //    Console.WriteLine($"Estimated Cost: {foundShipment.EstimatedCost}");
            //}
            //else
            //{
            //    Console.WriteLine("Shipment not found.");
            //}

            //Console.Write("\nEnter tracking code to remove: ");
            //string removeCode = Console.ReadLine();

            //bool removed = center.RemoveShipment(removeCode);

            //Console.WriteLine(
            //    removed ? "Shipment removed successfully." : "Shipment not found."
            //);

            //Console.WriteLine("\n========== REMAINING SHIPMENTS ==========");
            //center.PrintAllShipments();



            #endregion
            #region task

            //CreditCard creditCard = new CreditCard(500, 300);

            //bool creditResult = ProcessPayment(creditCard, 700);

            //Console.WriteLine("===== Credit Card =====");
            //Console.WriteLine($"Success: {creditResult}");
            //Console.WriteLine($"Remaining Balance: {creditCard.Balance}");

            //DebitCard debitCard = new DebitCard(500);

            //bool debitResult = ProcessPayment(debitCard, 700);

            //Console.WriteLine("\n===== Debit Card =====");
            //Console.WriteLine($"Success: {debitResult}");
            //Console.WriteLine($"Remaining Balance: {debitCard.Balance}");
            #endregion
        }
        public static bool ProcessPayment(PaymentMethod paymentMethod, decimal amount)
        {
            return paymentMethod.Charge(amount);
        }
        static DeliveryAddress ReadAddress()
        {
            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Postal Code: ");
            int postalCode = int.Parse(Console.ReadLine());

            return new DeliveryAddress(street, city, postalCode);
        }
    }
    }
