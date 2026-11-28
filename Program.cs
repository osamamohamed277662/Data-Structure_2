using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{

    static void Main(string[] args)
    {

        Hashtable hashtable = new Hashtable();
        hashtable.Add("Key1", "value1");
        hashtable.Add("Key2", "value2");
        hashtable.Add("Key3", "value3");

        Console.WriteLine($"Accessing Key 1: {hashtable["Key1"]}");

        hashtable["Key1"] = "NewValue1";

        hashtable.Remove("Key2");

        Console.WriteLine("\n Current Hashtable content:");

        foreach (DictionaryEntry entry in hashtable)
        {
            Console.WriteLine($"Key:- {entry.Key} , value {entry.Value}");
        }

        Console.ReadKey();
    }
}
