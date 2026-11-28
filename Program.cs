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

        HashSet<string> fruits = new HashSet<string> { "Apple", "Banana", "Cherry" };
        Console.WriteLine("Hashset item count " + fruits.Count.ToString());

        fruits.Remove("Banana");
        Console.WriteLine("Hashset item count After Removing Banana =" + fruits.Count.ToString());

        foreach (var item in fruits)
        {
            Console.WriteLine(item);
        }

        fruits.Clear();
        Console.WriteLine("Hashset item count After Clear = " + fruits.Count.ToString());


        Console.ReadKey();
    }
}
