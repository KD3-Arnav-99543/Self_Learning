using System;

class Singleton
{
    //static instance
    private static Singleton instance;

    private Singleton()
    {
        Console.WriteLine("singleton instance created");
    }
    public static Singleton GetInstance()
    {
        if (instance == null)
        {
            instance = new Singleton();
        }
        return instance;
    }
    public void DisplayMessage()
    {
        Console.WriteLine("Hello World!");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Singleton singleton = Singleton.GetInstance();
        singleton.DisplayMessage();
        Singleton s1 = Singleton.GetInstance();
        s1.DisplayMessage();
        if (singleton == s1)
        {
            Console.WriteLine("Both are same instance");
        }
    }
}