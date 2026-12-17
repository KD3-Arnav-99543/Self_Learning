using System;
using System.Collections.Generic;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Marks { get; set; }

    public Student(int id, string name , int marks)
    {
        RollNo = rollNo;
        Name = name;
        Marks = marks;
    }
}
class MarksComparer : IComparer<Student>
{
    public int Compare(Student x, Student y)
    {
        return x.Marks.CompareTo(y.Marks);
    }
}
class Program
{
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>
        {
            new Student(1, "Alice", 85),
            new Student(2, "Bob", 92),
            new Student(3, "Charlie", 78)
        };
        students.Sort(new MarksComparer());
        foreach (var student in students)
        {
            Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Marks: {student.Marks}");
        }
    }

}