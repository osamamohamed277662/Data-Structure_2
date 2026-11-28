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
        Dictionary<string, int> fruitBasket = new Dictionary<string, int>();
        fruitBasket.Add("Apple", 5);
        fruitBasket.Add("Banana", 2);
        //fruitBasket.Add("Banana", 5);
        fruitBasket.Add("Orange", 12);

        fruitBasket["Apple"] = 10;

        Console.WriteLine("\n Dictionary Content :");

        foreach (KeyValuePair<string, int> item in fruitBasket)     
        {

            Console.WriteLine($"Fruit: {item.Key}, Quantity: {item.Value}");

        }


        fruitBasket.Remove("Banana");
        Console.WriteLine("\n Dictionary Content After Removing Banana:");

        foreach (KeyValuePair<string,int> item in fruitBasket)
        {
            Console.WriteLine($"Fruit: {item.Key}, Quantity: {item.Value}");
        }

        Console.ReadKey();
    }
}
