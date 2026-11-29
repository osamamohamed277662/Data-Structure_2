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

        HashSet<int> numbers = new HashSet<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        var evenNumbers = numbers.Where(n => n % 2 == 0);
        Console.WriteLine("Even Numbers:");

        foreach (var number in evenNumbers)
        {
            Console.WriteLine(number);
        }

        var NumGreaterthan5 = numbers.Where(n => n > 5);
        Console.WriteLine("\nNumbers Greater Than 5:");
        foreach (var number in NumGreaterthan5)
        {
            Console.WriteLine(number);
        }


        HashSet<string> names = new HashSet<string> { "Alice", "Bob", "Charlie", "Daisy", "Ethan", "Fiona" };

        var namesstartswithc = names.Where(name => name.StartsWith("C"));

        Console.WriteLine("Names Starting with C:");

        foreach (var name in namesstartswithc)
        {
            Console.WriteLine(name);
        }

        var namelongerthan4 = names.Where(name => name.Length > 4);
        Console.WriteLine("\nNames Longer Than Four Characters:");
        foreach (var name in namelongerthan4)
        {
            Console.WriteLine(name);
        }

        Console.ReadKey();
    }
}
