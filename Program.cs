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
        SortedDictionary<string, int> sortedDict = new SortedDictionary<string, int>();
        sortedDict.Add("apple", 10);
        sortedDict.Add("banana", 20);
        sortedDict.Add("orange", 15);


        foreach (var item in sortedDict)
        {
            Console.WriteLine($"Key: {item.Key}, value: {item.Value}");
        }

        Console.WriteLine("\nAccessing values by key:");
        Console.WriteLine($"Value of 'apple' {sortedDict["apple"]}");
        Console.WriteLine($"Value of 'orange': {sortedDict["orange"]}");

        Console.WriteLine("\nChecking if a key exists:");
        Console.WriteLine($"Contains 'banana': {sortedDict.ContainsKey("banana")}");
        Console.WriteLine($"Contains 'grape': {sortedDict.ContainsKey("grape")}");

        sortedDict.Remove("banana");
        Console.WriteLine("\nContents of the SortedDictionary after removal:");
        foreach (var kvp in sortedDict)
        {
            Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
        }

        Console.ReadKey();
    }

}
