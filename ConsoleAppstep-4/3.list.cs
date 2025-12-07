using System;
using System.Collections.Generic;
namespace list
{
    class program
    {
        static void Main()
        {
            List<int> numbers = new List<int>() { 34, 55 };
            numbers.Add(1);
            numbers.Add(2);
            numbers.Add(3);
            numbers.Add(4);
            numbers.Add(5);
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }

            List<string> names = new List<string>() { "king", "queen" };
            names.Add("Bhanu");
            names.Add("queen");
            foreach (string s in names)
            {
                Console.WriteLine($"{s}");
            }


            List<bool> bools = new List<bool>() { true, false };
            bools.Add(true);
            bools.Add(false);
            

            foreach (bool b in bools)
            {
                Console.WriteLine(b);
            }


        }

    }
}