
using System;
using System.IO;
using System.Text.Json;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Course { get; set; }
}

class Program
{
    static void Main()
    {
        // Create Student Object
        Student student = new Student()
        {
            Id = 1,
            Name = "Rahul",
            Age = 22,
            Course = "C-DAC"
        };

        // 1. Serialization
        Console.WriteLine("===== SERIALIZATION =====");

        string json = JsonSerializer.Serialize(
            student,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }
        );

        Console.WriteLine(json);

        // Save JSON into file
        string filePath = "student.json";

        File.WriteAllText(filePath, json);

        Console.WriteLine("\nJSON saved successfully.");

        // 2. Deserialization
        Console.WriteLine("\n===== DESERIALIZATION =====");

        // Read JSON from file
        string jsonData = File.ReadAllText(filePath);

        // Convert JSON into Student Object
        Student deserializedStudent =
            JsonSerializer.Deserialize<Student>(jsonData);

        // Display Student Details
        Console.WriteLine("Student ID: " + deserializedStudent.Id);
        Console.WriteLine("Student Name: " + deserializedStudent.Name);
        Console.WriteLine("Student Age: " + deserializedStudent.Age);
        Console.WriteLine("Student Course: " + deserializedStudent.Course);
    }
}
