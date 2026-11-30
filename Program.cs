using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{

    static void Main(string[] args)
    {
        var sortedList = new SortedList<string, int>();
        sortedList.Add("Banana", 5);
        sortedList.Add("Orange", 3);
        sortedList.Add("Apple", 3);
        sortedList.Add("Dragon Fruit", 2);

        Console.WriteLine("Quantiy of apple: " + sortedList["Apple"]);
        Console.WriteLine("\n Iteration SortedList Elements:");

        foreach (var item in sortedList)
        {
            Console.WriteLine($"Key: {item.Key}, value: {item.Value}");
        }


        sortedList.Remove("Apple");
        Console.WriteLine("\n Iteration SortedList Elements:");

        foreach (var item in sortedList)
        {
            Console.WriteLine($"Key: {item.Key}, value: {item.Value}");
        }


        Console.ReadKey();
    }
}
