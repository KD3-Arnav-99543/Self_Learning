
using System;

class Program
{
    static void Main()
    {
        try
        {
            try
            {
                string input = "ABC";

                int number = Convert.ToInt32(input);

                Console.WriteLine("Number: " + number);
            }
            catch (FormatException ex)
            {
                throw new Exception(
                    "Error occurred while processing user input.",
                    ex
                );
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Outer Exception:");
            Console.WriteLine(ex.Message);

            Console.WriteLine("\nInner Exception:");
            Console.WriteLine(ex.InnerException.Message);

            Console.WriteLine("\nInner Exception Type:");
            Console.WriteLine(ex.InnerException.GetType().Name);
        }
    }
}
