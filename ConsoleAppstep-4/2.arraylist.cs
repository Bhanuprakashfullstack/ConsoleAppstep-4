using System;
using System.Collections;
namespace arraylist
{
    class program
    {
        static void Main()
        {
           ArrayList data =new ArrayList();
            data.Add("bhanu");
            data.Add(15);
            data.Add(24);
            data.Add("aits");

            //Console.WriteLine(data[0]);
            //Console.WriteLine(data[1]);
            //Console.WriteLine(data[2]);
            //Console.WriteLine(data[3]);
            //Console.WriteLine(data[4]);
            //foreach (var i in data)
            //{
            //    Console.WriteLine(i);
            //}

            data.RemoveAt(1);


            foreach (var i in data)
            {
                Console.WriteLine(i);
            }
        }
    }
    
}