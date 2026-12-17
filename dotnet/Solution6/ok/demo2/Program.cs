
using System;
using System.IO;

class Logger
{
    private string filePath = "application.log";

    // Write log message into file
    public void Log(string level, string message)
    {
        using (StreamWriter writer = new StreamWriter(filePath, true))
        {
            writer.WriteLine(
                DateTime.Now + " [" + level + "] " + message
            );
        }
    }

    // Information Log
    public void Info(string message)
    {
        Log("INFO", message);
    }

    // Warning Log
    public void Warning(string message)
    {
        Log("WARNING", message);
    }

    // Error Log
    public void Error(string message)
    {
        Log("ERROR", message);
    }

    // Read all logs
    public void ReadLogs()
    {
        Console.WriteLine("\n===== LOG FILE CONTENT =====");

        if (File.Exists(filePath))
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }
        else
        {
            Console.WriteLine("Log file does not exist.");
        }
    }
}

class Program
{
    static void Main()
    {
        Logger logger = new Logger();

        // Write different types of logs
        logger.Info("Application started successfully.");

        logger.Warning("Low disk space.");

        logger.Error("Database connection failed.");

        logger.Info("Application stopped.");

        // Display logs
        logger.ReadLogs();

        Console.WriteLine("\nLogs saved successfully.");
    }
}
3.Write a program to consume a REST API using HttpClient.3.Write a program to consume a REST API using HttpClient.