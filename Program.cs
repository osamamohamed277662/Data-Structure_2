using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

class Program
{

    static void Main(string[] args)
    {

        SortedSet<int> sortedSet = new SortedSet<int>() { 1, 2, 3, 4, 5 };


        var filteredSet = sortedSet.Where(kpv => kpv > 2);
        Console.WriteLine("Filtered Set:");
        foreach (var item in filteredSet)
        {
            Console.Write(item + " ");
        }

        Console.WriteLine();

        var sumset = sortedSet.Sum();
        Console.WriteLine("Sum of all elements: " + sumset);

        var maxset = sortedSet.Max();
        var minset = sortedSet.Min();

        Console.WriteLine("Maximum element: " + maxset);
        Console.WriteLine("Minimum element: " + minset);

        var descendingSet = sortedSet.OrderByDescending(x => x);
        foreach (var item in descendingSet)
        {
            Console.Write(item + " ");
        }



        SortedSet<int> numbers = new SortedSet<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        var evenNumberSquared = numbers.Where(x => x % 2 == 0).Select(x => x * x);
        Console.WriteLine("\nSquares of even numbers:");
        foreach (var item in evenNumberSquared)
        {
            Console.Write(item + " ");
        }


        Console.ReadKey();
    }

}
