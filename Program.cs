using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

class Program
{

    static void Main(string[] args)
    {
        SortedSet<int> sortedSet = new SortedSet<int>();


        sortedSet.Add(5);
        sortedSet.Add(2);
        sortedSet.Add(8);
        sortedSet.Add(3);

        foreach (var item in sortedSet)
        {
            Console.WriteLine(item);

        }


        int target = 3;
        if (sortedSet.Contains(target))     
        {
            Console.WriteLine($"Element {target} exists in the SortedSet.");

        }

        sortedSet.Remove(2);
        Console.WriteLine("SortedSet elements after removal:");
        foreach (var item in sortedSet)
        {
            Console.WriteLine(item);

        }




        Console.ReadKey();
    }

}
