
using System;

class Program
{
    static void Main()
    {
        try
        {
            try
            {
                int a = 10;
                int b = 0;

                int result = a / b;
            }
            catch (DivideByZeroException ex)
            {
                throw new Exception(
                    "Calculation failed.",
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
        }
    }
}
