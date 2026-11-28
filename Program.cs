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

        Dictionary<string, string> fruitsCategory = new Dictionary<string, string>
        {
            { "Apple", "Tree" },
            { "Banana", "Herb" },
            { "Cherry", "Tree" },
            { "Strawberry", "Bush" },
            { "Raspberry", "Bush" }
        };

        var groupedFruits = fruitsCategory.GroupBy(kpv => kpv.Value);

        foreach (var group in groupedFruits)
        {
            Console.WriteLine($"Category Key :{ group.Key}.");
            foreach (var Fruit in group)
            {
                Console.WriteLine($" - {Fruit.Key}.");

            }
        }

        Dictionary<string, int> fruitBasket = new Dictionary<string, int>
        {
            {"Apple",5 },
            {"Banana",2 },
            {"Orange",7 }
        };

        var SortedFilteredfruit = fruitBasket.Where(kpv => kpv.Value > 3).OrderBy(kpv => kpv.Key).
            Select(kpv => new { kpv.Key, kpv.Value });
        Console.WriteLine("\nSorted and Filtered Fruits:");
        foreach (var fruit in SortedFilteredfruit)
        {
            Console.WriteLine($"Fruit: {fruit.Key}, Quantity: {fruit.Value}");
        }

        Console.ReadKey();
    }
}
