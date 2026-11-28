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
        Dictionary<string, int> fruitBasket = new Dictionary<string, int>
        {
            {"Apple",5 },
            {"Banana",2 },
            {"Orange",7 }
        };

        foreach (var item in fruitBasket)
        {
            Console.WriteLine($"fruit: {item.Key}, Quantity : {item.Value}");

        }

        var fruitInfo = fruitBasket.Select(kpv => new { kpv.Key, kpv.Value });
        var fruitInfo2 = fruitBasket.Select(kpv =>  kpv.Key);
        Console.WriteLine("\n Selected Fruit Key \"Only\" ");

        foreach (var item in fruitInfo2)
        {
            Console.WriteLine($"fruit: {item}");
        }

        var FilterFruit = fruitBasket.Where(kpv => kpv.Value > 3);
        Console.WriteLine("\n Filtered Item > 3");
        foreach (var item in FilterFruit)
        {
            Console.WriteLine($"fruit: {item.Key}, Quantity : {item.Value}");
        }

        var SortedByQuantity = fruitBasket.OrderBy(kpv => kpv.Value);
        Console.WriteLine("\n Order By Quantity");
        foreach (var item in SortedByQuantity)
        {
            Console.WriteLine($"fruit: {item.Key}, Quantity : {item.Value}");

        }

        var SortedByQuantityDes = fruitBasket.OrderByDescending(kpv => kpv.Value);
        Console.WriteLine("\n Order By Quantity Descending");
        foreach (var item in SortedByQuantityDes)
        {
            Console.WriteLine($"fruit: {item.Key}, Quantity : {item.Value}");

        }


        int TotalQuantitySum = fruitBasket.Sum(kpv => kpv.Value);
        Console.WriteLine($"\nTotal Quantity : {TotalQuantitySum}");

        int MinQuantity = fruitBasket.Min(kpv => kpv.Value);
        Console.WriteLine($"\n Min Quantity : {MinQuantity}");



        int GetQuantity(KeyValuePair<string, int> kpv)
        {
            return kpv.Value;
        }

        int MaxQuantity = fruitBasket.Max(GetQuantity);
        Console.WriteLine($"\n Max Quantity : {MaxQuantity}");

        double AverageQuantity = fruitBasket.Average(kpv => kpv.Value);
        Console.WriteLine($"\n Average Quantity : {AverageQuantity}");


        Console.ReadKey();
    }
}
