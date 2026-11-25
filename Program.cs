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

        int[] numbersArray = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        List<int> NumbersList = new List<int>(numbersArray);

        Console.WriteLine("List Element: " + string.Join(" , ", NumbersList));

        Console.ReadKey();

    }
}
