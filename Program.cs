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
        SortedList<int, string> sortedList = new SortedList<int, string>()
        {
            {1,"One" },
            {3,"Three" },
            {2,"Two" },
            {4,"four" }
        };

        var querryExpressionSyntax = from kvp in sortedList
                                     where kvp.Key > 1
                                     select kvp;

        Console.WriteLine("Query Expression Syntax Results:");

        foreach (var item in querryExpressionSyntax)
        {
            Console.WriteLine($"{item.Key}:{item.Value}");
        }


        var methodSyntax = sortedList.Where(kpv => kpv.Key > 1);
        Console.WriteLine("\nMethod Syntax Results:");
        foreach (var item in methodSyntax)
        {
            Console.WriteLine($"{item.Key}:{item.Value}");
        }


        int specificvalue = 2;
        var filteredByKey = sortedList.Where(kpv => kpv.Key > specificvalue);
        Console.WriteLine($"\nEntries with keys greater than {specificvalue}:");

        foreach (var item in filteredByKey)
        {
            Console.WriteLine($"{item.Key}:{item.Value}");
        }


        Console.ReadKey();
    }
}
