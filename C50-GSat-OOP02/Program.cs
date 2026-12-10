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
        }
    }
}
