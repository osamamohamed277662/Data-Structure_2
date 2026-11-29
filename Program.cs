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
        HashSet<int> set1 = new HashSet<int> { 1, 2, 3 };
        HashSet<int> set2 = new HashSet<int> { 3, 4, 5 };

        set1.SymmetricExceptWith(set2);
        Console.WriteLine("Symmitric Difference Of Sets ");

        foreach (var item in set1)
        {
            Console.WriteLine(item);
        }

        Console.ReadKey();
    }
}
