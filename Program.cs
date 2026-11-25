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
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        int[] ListToArray = numbers.ToArray();
        Console.WriteLine("Array Element : " + string.Join(" , ", ListToArray));

        Console.ReadKey();

    }
}
