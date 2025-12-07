using System;
using System.Collections.Generic;


class hashset
{
    static void Main()
    {
        HashSet<string> list = new HashSet<string>();
        list.Add("bhanu");
        list.Add("prakash");
        list.Add("lakshmi");
        foreach (var item in list)
        {
            Console.WriteLine(item);
        }
    }
}