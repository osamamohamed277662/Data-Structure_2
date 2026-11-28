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


        Console.WriteLine($"Apple Before Change From 5 to 10 is : {fruitBasket["Apple"]}");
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

        if (fruitBasket.TryGetValue("Apple", out int appleQuantity)) 
        {
            Console.WriteLine($"\nApple Quantity {appleQuantity}");
        }
        else
        {
            Console.WriteLine("Apple Not Found ");
        }

        if (fruitBasket.TryGetValue("Binnaple", out int BinappleQuantity))
        {
            Console.WriteLine($"\nApple Quantity {BinappleQuantity}");
        }
        else
        {
            Console.WriteLine("Binapple Not Found ");
        }


        Console.ReadKey();
    }
}
