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
        List<Student> Students = new List<Student>
        {
            new Student("Osama",22),
            new Student("Mostafa",30),
            new Student("ali",66),
            new Student("Mona",55),
            new Student("Samy",80),

        };
        Students.Add(new Student("Mohamed", 10));

        foreach (Student student in Students)
        {
            Console.WriteLine($"Name :{student.Name} , Age: {student.age}");
        }

        Student FoundPerson = Students.Find(student => student.Name == "ali");

        if (FoundPerson != null)    
        {
            Console.WriteLine($" Found Student Name :{FoundPerson.Name} , Age: {FoundPerson.age}");

        }

        Student FoundBuLINQ = Students.FirstOrDefault(St => St.age == 55);

        if (FoundBuLINQ != null)
        {
            FoundBuLINQ.age = 27;
            Console.WriteLine($" FoundBuLINQ Student Name :{FoundBuLINQ.Name} , Age: {FoundBuLINQ.age}");

        }

        List<Student> FindAllUnder30 = Students.FindAll(st => st.age < 30);

        foreach (var student in FindAllUnder30)
        {
            Console.WriteLine($"Name :{student.Name} , Age: {student.age}");

        }

        bool ExistAbove40 = Students.Exists(st => st.age > 40);
        Console.WriteLine($"Name Of Student Above 40 : {ExistAbove40}");


        Students.RemoveAll(st => st.age > 40);
        foreach (Student student in Students)
        {
            Console.WriteLine($"Name :{student.Name} , Age: {student.age}");
        }

        Console.ReadKey();

    }
}
