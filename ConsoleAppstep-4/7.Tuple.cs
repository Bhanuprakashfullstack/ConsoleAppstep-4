using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppstepTuple
{
     class tuple
    {
        static void Main()
        {

            Tuple<int, string> myTuple = new Tuple<int, string>(1, "Hello");
            Console.WriteLine("Item1: " + myTuple.Item1);
            Console.WriteLine("Item2: " + myTuple.Item2);


            Tuple<int, string, bool> anotherTuple = Tuple.Create(2, "Bhanu prakash raju", true);
            Console.WriteLine(anotherTuple.Item1);
            Console.WriteLine(anotherTuple.Item2);
            Console.WriteLine(anotherTuple.Item3);







            // Creating a tuple with three elements
            var person = Tuple.Create("Alice", 30, "Engineer");
            // Accessing tuple elements
            Console.WriteLine("Name: " + person.Item1);
            Console.WriteLine("Age: " + person.Item2);
            Console.WriteLine("Occupation: " + person.Item3);
        }
    }
}
