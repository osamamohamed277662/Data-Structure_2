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

        HashSet<string> fruits = new HashSet<string>();
        fruits.Add("Apple");
        fruits.Add("Banana");
        fruits.Add("Cherry");


        // Trying to add a duplicate element
        fruits.Add("Apple"); // This will not be added
        fruits.Add("Apple"); 
        fruits.Add("Apple");

        foreach (var item in fruits)
        {
            Console.WriteLine(item);
        }

        Console.ReadKey();
    }
}
