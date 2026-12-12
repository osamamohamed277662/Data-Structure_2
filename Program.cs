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
        ArrayList arrList = new ArrayList();

        arrList.Add(10);
        arrList.Add(20);
        arrList.Add(30);

        foreach (var item in arrList)
        {
            Console.WriteLine(item);
        }

        arrList.Remove(20);
        Console.WriteLine("\nAfter removing an element:");

        foreach (var item in arrList)
        {
            Console.WriteLine(item);
        }


        ArrayList list = new ArrayList(); // Creating an ArrayList
        list.Add(10); // Adding elements
        list.Add("Hello");
        list.Add(true);
        Console.WriteLine("Total elements in ArrayList: " + list.Count);

        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine("Index " + i + ": " + list[i]);

        }


        Console.ReadKey();
    }

}
