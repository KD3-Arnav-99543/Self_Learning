using System

class Student
{
    static string college;
    int rollno;
    string name;

    // static constructor
    static Student()
    {
        college = "Sunbeam College of Engineering and Technology";
        Console.WriteLine("Static constructor called");
    }
    public Student(int r, string n)
    {
        rollno = r;
        name = n;
        Console.WriteLine("Parameterized constructor called");
    }
    public void display()
    {
        Console.WriteLine("Roll No: " + rollno);
        Console.WriteLine("Name: " + name);
        Console.WriteLine("College: " + college);
    }

}
class Program
{
    static void Main(string[] args)
    {
        Student s1 = new Student(101, "John");
        s1.display();
        Console.WriteLine();
        Student s2 = new Student(102, "Alice");
        s2.display();
    }
}
