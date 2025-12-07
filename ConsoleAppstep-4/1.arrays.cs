using System;
namespace collections
{
    class program
    {
        static void Main()
        {
            studentnames();
        }

        static void studentnames()
        {
            string[] names = new string[4];
            names[0] = "bhanu";
            names[1] = "geya";
            names[2] = "rajitha";
            names[3] = "raju";
            //Console.WriteLine(names);
            //Console.WriteLine(names[0]);
            //Console.WriteLine(names[1]);
            //Console.WriteLine(names[2]);
            //Console.WriteLine(names[3]);
            //Console.WriteLine(names[4]);

            names[0] = "Bhanu porakash raju";
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }


            int indexof= Array.IndexOf(names,"raju");
            Console.WriteLine(indexof);

            string val = names[1];
            Console.WriteLine(val.Length);




            }
        }
    }