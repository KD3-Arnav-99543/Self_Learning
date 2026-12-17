using System;

class Program
{
    static void Main()
    {
        try
        {
            int a = 10, b = 0;
            int result = a / b; // This will throw a DivideByZeroException
            Console.WriteLine("Result: " + result);

        }
        catch(DivideByZeroException ex)
        {
            Console.WriteLine("cannot divide by zero");
        }
        finally
        {
            Console.WriteLine("Execution completed.");
        }
    }
}
