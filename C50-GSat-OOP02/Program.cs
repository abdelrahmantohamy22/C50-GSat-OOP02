using System.Reflection;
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
            
            #endregion
        }
    }
}
