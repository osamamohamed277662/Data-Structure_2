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
        HashSet<int> set2 = new HashSet<int> { 1, 2, 3 };
        HashSet<int> set3 = new HashSet<int> { 3, 4, 5 };


        Console.WriteLine("se1 equal set2 : " + set1.SetEquals(set2));
        Console.WriteLine("se1 equal set2 : " + set1.SetEquals(set3));

        HashSet<int> set4 = new HashSet<int> { 1, 2 };
        HashSet<int> set5 = new HashSet<int> { 1, 2, 3, 4, 5 };

        Console.WriteLine("se4 Is subset set5 : " + set4.IsSubsetOf(set5));
        Console.WriteLine("se5 Is subset set4 : " + set5.IsSubsetOf(set4));

        Console.WriteLine("se4 Is superset of set5 : " + set4.IsSupersetOf(set5));
        Console.WriteLine("se5 Is superset set4 : " + set5.IsSupersetOf(set4));

        HashSet<int> set6 = new HashSet<int> { 1, 2, 3 };
        HashSet<int> set7 = new HashSet<int> { 3, 4, 5 };
        HashSet<int> set8 = new HashSet<int> { 6, 7, 8 };

        Console.WriteLine("set6 Is overlaps set7 : " + set6.Overlaps(set7));
        Console.WriteLine("se6 Is overlaps set8 : " + set6.IsSubsetOf(set8));

        Console.ReadKey();
    }
}
