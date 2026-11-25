using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Student
{

    public string Name { get; set; }
    public int age { get; set; }
    public Student(string name, int age)
    {
        Name = name;
        this.age = age;
    }
}
class Program
{

    static void Main(string[] args)
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        bool exists = numbers.Exists(n => n > 3); // Returns true because there is at least one element greater than 3
        bool listany = numbers.Any(n => n > 3);
        Console.WriteLine(listany);

        Console.WriteLine(exists);

        int[] Arrnumbers = { 1, 2, 3, 4, 5 };
        bool any = Arrnumbers.Any(n => n > 3); // Returns true because there is at least one element greater than 3
        Console.WriteLine(any);

        Console.ReadKey();
    }
}
