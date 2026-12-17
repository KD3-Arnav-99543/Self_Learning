
using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("Enter first number:");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter second number:");
            int b = Convert.ToInt32(Console.ReadLine());

            int result = a / b;

            int[] numbers = { 10, 20, 30 };

            Console.WriteLine("Enter array index:");
            int index = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Result: " + result);
            Console.WriteLine("Array Element: " + numbers[index]);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Error: Cannot divide by zero.");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Error: Please enter valid numbers.");
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("Error: Invalid array index.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("General Error: " + ex.Message);
        }

        Console.WriteLine("Program continues...");
    }
}
