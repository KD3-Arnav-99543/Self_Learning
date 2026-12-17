
using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter first number: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number: ");
            int b = Convert.ToInt32(Console.ReadLine());

            int result = a / b;

            int[] numbers = { 10, 20, 30 };

            Console.Write("Enter array index: ");
            int index = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Division Result: " + result);
            Console.WriteLine("Array Element: " + numbers[index]);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Divide By Zero Error: " + ex.Message);
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Format Error: " + ex.Message);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("Index Error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("General Error: " + ex.Message);
        }

        Console.WriteLine("Program execution completed.");
    }
}
