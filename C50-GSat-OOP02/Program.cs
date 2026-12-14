using Microsoft.VisualBasic;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP02
{
    internal class Program
    {
        public struct DeliveryAddress
        {
            public string City;
            public string Street;

            public DeliveryAddress(string city, string street)
            {
                City = city;
                Street = street;
            }

            public override string ToString()
            {
                return Street + ", " + City;
            }
        }
        public class Shipment
        {
            private string trackingCode;
            private string description;
            private decimal weight;
            private decimal deliveryFee;

            public string TrackingCode
            {
                get { return trackingCode; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Tracking code cant be empty");
                    trackingCode = value;
                }
            }

            public string Description
            {
                get { return description; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Description cant be empty");
                    description = value;
                }
            }

            public decimal Weight
            {
                get { return weight; }
                set
                {
                    if (value <= 0)
                        throw new ArgumentException("Weight must be more than 0");
                    weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                set
                {
                    if (value < 0)
                        throw new ArgumentException("Delivery fee cant be negative");
                    deliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

           
            public virtual decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

           
            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
                : this(trackingCode, description, weight, deliveryFee, new DeliveryAddress("Unknown", "Unknown"))
            {
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                DeliveryFee = newFee;
            }

            protected void PrintBasicInfo()
            {
                Console.WriteLine("Tracking Code : " + TrackingCode);
                Console.WriteLine("Description   : " + Description);
                Console.WriteLine("Weight        : " + Weight + " KG");
                Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
            }

            public virtual void PrintShipment()
            {
                PrintBasicInfo();
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }
        }
        public class StandardShipment : Shipment
        {
            public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Standard Shipment\n");
                base.PrintShipment();
            }
        }
        public class ExpressShipment : Shipment
        {
            private decimal extraFee;

            public decimal ExtraFee
            {
                get { return extraFee; }
                set
                {
                    if (value < 0)
                        throw new ArgumentException("Extra fee cant be negative");
                    extraFee = value;
                }
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + ExtraFee; }
            }

            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment\n");
                PrintBasicInfo();
                Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }
        }
        public class InternationalShipment : Shipment
        {
            private string destinationCountry;
            private decimal customsFee;

            public string DestinationCountry
            {
                get { return destinationCountry; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Country cant be empty");
                    destinationCountry = value;
                }
            }

            public decimal CustomsFee
            {
                get { return customsFee; }
                set
                {
                    if (value < 0)
                        throw new ArgumentException("Customs fee cant be negative");
                    customsFee = value;
                }
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + CustomsFee; }
            }

            public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment\n");
                PrintBasicInfo();
                Console.WriteLine("Destination Country : " + DestinationCountry);
                Console.WriteLine("Customs Fee         : " + CustomsFee + " EGP");
                Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
            }
        }
        public class DeliveryCenter
        {
            public string CenterName { get; set; }

            private Shipment[] shipments = new Shipment[20];
            private int count = 0;

            public DeliveryCenter(string centerName)
            {
                CenterName = centerName;
            }

            
            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= count)
                        return null;
                    return shipments[index];
                }
            }

            
            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                            return shipments[i];
                    }
                    return null;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (count >= shipments.Length)
                {
                    Console.WriteLine("Center is full");
                    return false;
                }
                shipments[count] = shipment;
                count++;
                Console.WriteLine("Shipment Added Successfully.");
                return true;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                       
                        for (int j = i; j < count - 1; j++)
                        {
                            shipments[j] = shipments[j + 1];
                        }
                        shipments[count - 1] = null;
                        count--;
                        return true;
                    }
                }
                return false;
            }

            public void PrintAllShipments()
            {
                for (int i = 0; i < count; i++)
                {
                    shipments[i].PrintShipment();
                    Console.WriteLine("\n----------------------------------------\n");
                }
            }
        }
        static void Main(string[] args)
        {
            #region Question 1
            //A class is a reference type(stored on the heap via a reference), whereas a
            //struct is a value type(stores its data directly by value). Copying a class variable copies
            //the reference so changes through one reference affect the other, while copying a struct copies the entire value into an independent copy.In addition, a class supports inheritance and can be null, while a struct cannot inherit from another class or struct
            //(though it can implement interfaces) and cannot be null unless nullable
            //-----------------------------------------------------------------
            //Classes are more suitable for large applications because copying
            //    a reference is much cheaper than repeatedly copying large value types across method calls and assignments.They also support full inheritance and polymorphism for scaling complex domain models, allow shared state across different parts of a system when needed,
            //     and offer greater flexibility with nullability and object lifecycles.
            #endregion

            #region Question 2
            //a) Which class is the parent class?
            // Shipment is the parent class (base class)
            //b) Which class is the child class?
            // ExpressShipment is the child class (derived class), as it inherits from Shipment using : Shipment.
            //c) What members are inherited by ExpressShipment?
            // ExpressShipment inherits the TrackingCode property(along with its get and set accessors) from Shipment, in addition to standard members inherited from System.Object.
            //     d) Why is inheritance better than duplicating the same code in multiple classes?
            //Inheritance avoids code duplication by keeping shared properties
            //and behavior in a single base class, making the code easier to maintain and update in one place.If a rule or property changes later, you only update Shipment instead of hunting down every derived class, while still letting child classes l
            //ike ExpressShipment add their own specific members such as ExtraFee.
            #endregion

            #region Shipment


            static void Main(string[] args)
            {
                Console.WriteLine("Enter Delivery Center Name:");
                string name = Console.ReadLine();
                DeliveryCenter center = new DeliveryCenter(name);

                
                Console.WriteLine("\n--- Standard Shipment ---");
                Console.Write("Tracking Code: ");
                string code1 = Console.ReadLine();
                Console.Write("Description: ");
                string desc1 = Console.ReadLine();
                Console.Write("Weight: ");
                decimal weight1 = decimal.Parse(Console.ReadLine());
                Console.Write("Delivery Fee: ");
                decimal fee1 = decimal.Parse(Console.ReadLine());
                Console.Write("City: ");
                string city1 = Console.ReadLine();
                Console.Write("Street: ");
                string street1 = Console.ReadLine();
                StandardShipment s1 = new StandardShipment(code1, desc1, weight1, fee1, new DeliveryAddress(city1, street1));

                
                Console.WriteLine("\n--- Express Shipment ---");
                Console.Write("Tracking Code: ");
                string code2 = Console.ReadLine();
                Console.Write("Description: ");
                string desc2 = Console.ReadLine();
                Console.Write("Weight: ");
                decimal weight2 = decimal.Parse(Console.ReadLine());
                Console.Write("Delivery Fee: ");
                decimal fee2 = decimal.Parse(Console.ReadLine());
                Console.Write("City: ");
                string city2 = Console.ReadLine();
                Console.Write("Street: ");
                string street2 = Console.ReadLine();
                Console.Write("Extra Fee: ");
                decimal extra = decimal.Parse(Console.ReadLine());
                ExpressShipment s2 = new ExpressShipment(code2, desc2, weight2, fee2, new DeliveryAddress(city2, street2), extra);

               
                Console.WriteLine("\n--- International Shipment ---");
                Console.Write("Tracking Code: ");
                string code3 = Console.ReadLine();
                Console.Write("Description: ");
                string desc3 = Console.ReadLine();
                Console.Write("Weight: ");
                decimal weight3 = decimal.Parse(Console.ReadLine());
                Console.Write("Delivery Fee: ");
                decimal fee3 = decimal.Parse(Console.ReadLine());
                Console.Write("City: ");
                string city3 = Console.ReadLine();
                Console.Write("Street: ");
                string street3 = Console.ReadLine();
                Console.Write("Destination Country: ");
                string country = Console.ReadLine();
                Console.Write("Customs Fee: ");
                decimal customs = decimal.Parse(Console.ReadLine());
                InternationalShipment s3 = new InternationalShipment(code3, desc3, weight3, fee3, new DeliveryAddress(city3, street3), country, customs);

                Console.WriteLine();
                center.AddShipment(s1);
                center.AddShipment(s2);
                center.AddShipment(s3);

                Console.WriteLine("\n========================================");
                Console.WriteLine("Delivery Center : " + center.CenterName);
                Console.WriteLine("========================================");
                center.PrintAllShipments();

                // search using the indexer
                Console.WriteLine("Enter Tracking Code to Search:");
                string searchCode = Console.ReadLine();
                Shipment found = center[searchCode];
                if (found != null)
                {
                    Console.WriteLine("\nShipment Found:\n");
                    found.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Shipment Not Found.");
                }

               
                Console.WriteLine("\nEnter Tracking Code to Remove:");
                string removeCode = Console.ReadLine();
                if (center.RemoveShipment(removeCode))
                    Console.WriteLine("\nShipment Removed Successfully.");
                else
                    Console.WriteLine("\nShipment Not Found.");

                Console.WriteLine("\n========================================");
                Console.WriteLine("Remaining Shipments");
                Console.WriteLine("========================================\n");
                center.PrintAllShipments();
            }
        }
            #endregion
    }
    
}
