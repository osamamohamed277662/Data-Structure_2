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
        int[] array = new int[] { 1, 2, 2, 3, 4, 4, 5 };

        HashSet<int> UniqueNumbers = new HashSet<int>(array);

        foreach (var number in UniqueNumbers)
        {
            Console.WriteLine(number);
        }

        Console.ReadKey();
    }
}
