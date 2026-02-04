using System;//predefined namespace .created by Microsoft team 
using System.Collections.Generic;//predefined namespace .created by Microsoft team 
using System.Linq;//predefined namespace .created by Microsoft team 
using System.Text;//predefined namespace .created by Microsoft team 
using System.Threading.Tasks;

namespace ReflectionUsage
{
    internal class Program
    {
        //In C#, reflection is a process to get metadata of a type at runtime. 
        //The System.Reflection namespace contains required classes for reflection.
        static void Main(string[] args)
        {
            Console.WriteLine("Hai");

            int a = 10;//varaiable created and initialize the value
            //GetType() is a predefined method it will get the base type of the given datatype.
            Type type = a.GetType();
            Console.WriteLine(type);//it will print   "System.Int32"
            Console.ReadLine();
        }
    }
}
