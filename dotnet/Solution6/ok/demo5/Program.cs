
using System;
using System.IO;

// Custom class implementing IDisposable
class FileManager : IDisposable
{
    private StreamWriter writer;

    public FileManager(string fileName)
    {
        writer = new StreamWriter(fileName, true);

        Console.WriteLine("File Opened Successfully.");
    }

    // Write data into file
    public void WriteData(string message)
    {
        writer.WriteLine(message);

        Console.WriteLine("Data Written: " + message);
    }

    // Dispose method
    public void Dispose()
    {
        if (writer != null)
        {
            writer.Dispose();

            writer = null;

            Console.WriteLine("File Resource Released.");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Program Started.");

        // Using statement
        using (FileManager file = new FileManager("data.txt"))
        {
            file.WriteData("Hello C#");
            file.WriteData("Learning IDisposable");
            file.WriteData("Learning Using Statement");
        }

        Console.WriteLine("\nOutside Using Block.");

        Console.WriteLine("Program Completed.");
    }
}
