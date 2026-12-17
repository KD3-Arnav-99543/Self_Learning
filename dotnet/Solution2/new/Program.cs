using System;
class Parent
{
    public void Show()
    {
        Console.WriteLine("Parent constructor  called ");
    }
}
class Child : Parent
{
    public void Show()
    {
        Console.WriteLine("child constructor called ");
    }
}
class Program
{
    static void Main()
    {
        Parent p = new Parent();
        p.Show();
        Child c = new Child();
        c.Show();
        Parent p1 = new Child();
        p1.Show();
    }
}