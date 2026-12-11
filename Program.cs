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

        SortedSet<int> set1 = new SortedSet<int>() { 1, 2, 3, 4, 5 };
        SortedSet<int> set2 = new SortedSet<int>() { 3, 4, 5, 6, 7 };


        SortedSet<int> unionset = new SortedSet<int>(set1);

        unionset.UnionWith(set2);
        Console.WriteLine("\nUnion:");
        foreach (int item in unionset)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();

        SortedSet<int> intersectSet = new SortedSet<int>(set1);
        intersectSet.IntersectWith(set2);
        Console.WriteLine("\nIntersection:");
        foreach (int item in intersectSet)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();

        SortedSet<int> differenceSet = new SortedSet<int>(set1);
        differenceSet.ExceptWith(set2);
        Console.WriteLine("\nDifference (set1 - set2):");
        foreach (int item in differenceSet)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();



        Console.WriteLine("\nSubset:");
        if (set1.IsSubsetOf(set2))
            Console.WriteLine("Set1 is a subset of Set2");
        else
            Console.WriteLine("Set1 is not a subset of Set2");


        Console.WriteLine("\nSuperset:");
        if (set1.IsSupersetOf(set2))
            Console.WriteLine("Set1 is a superset of Set2");
        else
            Console.WriteLine("Set1 is not a superset of Set2");

        bool areEqual = set1.SetEquals(set2);
        Console.WriteLine("Are set1 and set2 equal? " + areEqual);


        bool isSubset = set1.IsSubsetOf(set2);
        Console.WriteLine("Is set1 a subset of set2? " + isSubset);

        bool isSuperset = set1.IsSupersetOf(set2);
        Console.WriteLine("Is set1 a superset of set2? " + isSuperset);



        Console.ReadKey();
    }

}
