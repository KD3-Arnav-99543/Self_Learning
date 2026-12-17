using System;

class Person
{
    public string Name;

    //Parent class constructor
    public Person(string name)
    {
        Name = name;
        Console.WriteLine("Person constructor called");
    }

}
class Student : Person
{
    public int RollNo;
    public Student():this("Rahul")
    {
        Console.WriteLine("DEFAULT CONSTRUCTOR CALLED");
    }
    public Student(string name):base(name)
    {
        Console.WriteLine("PARAMETRIZED CONSTRUCTOR CALLED");
    }
    public void Display()
    {
        Console.WriteLine("Name: "+Name);
        Console.WriteLine("Roll No:"+ RollNo);
    }
    class Program
    {
        static void Main()
        {
            Student s1 = new Student();
            s1.Display();

        }
    }

}