using System;

namespace ILInspection
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 10;
            int b = 20;

            int sum = Add(a, b);
            Console.WriteLine("Sum ="+sum); 
        }
        static int Add(int x, int y)
        {
            return x + y;
        }
    }
}