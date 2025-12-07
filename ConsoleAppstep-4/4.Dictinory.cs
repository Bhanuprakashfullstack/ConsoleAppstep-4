using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace dictionary
{
    class program

    {
        static void Main()
        {
            Dictionary<int, string> dic = new Dictionary<int, string>();
            dic.Add(1, "Bhanuprakash");
            dic.Add(5, "kala");
            dic.Add(2, "lakashmi");
            dic.Add(26, "sekharraju");
            dic.Add(19, "Bhanuprakash");

            foreach (var item in dic)
            {
                Console.WriteLine(item);
            }




            var remove = dic.Remove(1);
            Console.WriteLine(remove);


            Dictionary<string,int> value= new Dictionary<string,int>();
            value.Add("bhanu", 1);
            value.Add("ram", 2);
            value.Add("seetha", 2);
            value.Add("prakash", 5);
            foreach (object v in value)
            {
                Console.WriteLine(v);
            }


            Dictionary<string,bool> info= new Dictionary<string,bool>();
            info.Add("ismarried", true);
            info.Add("isactive", false);
            foreach (object b in info)
            {
                Console.WriteLine(b);
            }








        }
    }
}
