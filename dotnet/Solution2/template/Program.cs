using System;

abstract class Beverage
{
    // Template Method
    public void PrepareBeverage()
    {
        BoilWater();
        AddMainIngredient();
        PourInCup();
        AddExtras();
    }

    void BoilWater()
    {
        Console.WriteLine("Boiling Water");
    }

    abstract void AddMainIngredient();

    void PourInCup()
    {
        Console.WriteLine("Pouring into Cup");
    }

    virtual void AddExtras()
    {
        Console.WriteLine("Adding Extras");
    }
}

class Tea : Beverage
{
    override void AddMainIngredient()
    {
        Console.WriteLine("Adding Tea Leaves");
    }

    override void AddExtras()
    {
        Console.WriteLine("Adding Sugar and Milk");
    }
}

class Coffee : Beverage
{
    override void AddMainIngredient()
    {
        Console.WriteLine("Adding Coffee Powder");
    }

    override void AddExtras()
    {
        Console.WriteLine("Adding Sugar and Milk");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Preparing Tea ---");
        Beverage tea = new Tea();
        tea.PrepareBeverage();

        Console.WriteLine();

        Console.WriteLine("--- Preparing Coffee ---");
        Beverage coffee = new Coffee();
        coffee.PrepareBeverage();
    }
}