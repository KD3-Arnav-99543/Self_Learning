
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 1. LIST
        Console.WriteLine("----- LIST -----");

        List<string> students = new List<string>();

        students.Add("Rahul");
        students.Add("Amit");
        students.Add("Priya");

        foreach (string s in students)
        {
            Console.WriteLine(s);
        }


        // 2. DICTIONARY
        Console.WriteLine("\n----- DICTIONARY -----");

        Dictionary<int, string> studentData =
            new Dictionary<int, string>();

        studentData.Add(101, "Rahul");
        studentData.Add(102, "Amit");
        studentData.Add(103, "Priya");

        foreach (var item in studentData)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }


        // 3. QUEUE
        Console.WriteLine("\n----- QUEUE -----");

        Queue<string> queue = new Queue<string>();

        queue.Enqueue("Rahul");
        queue.Enqueue("Amit");
        queue.Enqueue("Priya");

        Console.WriteLine("First Person: " + queue.Peek());

        while (queue.Count > 0)
        {
            Console.WriteLine(queue.Dequeue());
        }


        // 4. STACK
        Console.WriteLine("\n----- STACK -----");

        Stack<string> stack = new Stack<string>();

        stack.Push("Plate 1");
        stack.Push("Plate 2");
        stack.Push("Plate 3");

        Console.WriteLine("Top Element: " + stack.Peek());

        while (stack.Count > 0)
        {
            Console.WriteLine(stack.Pop());
        }


        // 5. HASHSET
        Console.WriteLine("\n----- HASHSET -----");

        HashSet<int> ids = new HashSet<int>();

        ids.Add(101);
        ids.Add(102);
        ids.Add(103);
        ids.Add(101); // Duplicate value

        foreach (int id in ids)
        {
            Console.WriteLine(id);
        }

        Console.WriteLine("Total Unique IDs: " + ids.Count);
    }
}
