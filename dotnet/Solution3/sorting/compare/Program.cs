using System;
using System.Collections.Generic;
class Student : IComparable<Student>
{
    public int RollNo { get; set; }
    public string Name { get; set; }
    public int Marks { get; set; }
    public Student (int rollNo , sting name , int marks)
    {
        RollNo = rollNo;
        Name = name;
        Marks = marks;
    }
    public int CompareTo(Student other)
    {
        return this.Marks.CompareTo(other.Marks);
    }
}
class Program
{
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>();
        students.Add(new Student(101, "AK", 55));
        students.Add(new Student (102, "BK", 75));
        students.Add(new Student(103, "CK", 65));

        Console.WriteLine("Before Sorting");
        foreach (var student in students)
        {
            Console.WriteLine($"Roll No: {student.RollNo}, Name: {student.Name}, Marks: {student.Marks}");
        }

        students.Sort();
        Console.WriteLine("After Sorting");
        foreach (var student in students)
        {
            Console.WriteLine($"Roll No: {student.RollNo}, Name: {student.Name}, Marks: {student.Marks}");
        }
    }
}
