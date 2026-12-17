using System;

class Calculator
{
    static int Add(int x, int y)
    {
        return x + y;
    }
    static void Main()
    {
        int result = Add(10, 20);
        Console.WriteLine("Sum = " + result);
    }
}