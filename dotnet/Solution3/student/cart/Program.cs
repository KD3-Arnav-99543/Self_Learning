using System;
using System.Collections.Generic;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }

    public Product(int id, string name, double price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
}
class ShoppingCart
{
    private List<Product> cart = new List<Product>();

    public void AddProduct(Product p)
    {
        cart.Add(p);
        Console.WriteLine($"{p.Name} added to cart.");
    }
    public void RemoveProduct(int id)
    {
        Product p = cart.Find(product => product.iD == id);


        if (p ! = null)
        {
            cart.Remove(p);
            Console.WriteLine($"{p.Name} removed from cart.");
        }
        else
        {
            Console.WriteLine($"Product with ID {id} not found in cart."); 
        }
    }
    public void DisplayCart()
    {
            Console.WriteLine("Shopping Cart: ");
            foreach(Product p in cart)
        {
            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}");
        }
    }
    public void CalaculateTotal()
    {
        double total = 0;
        foreach (Product p in cart)
        {
            total += p.Price;
        }
        Console.WriteLine($"Total Price: {total}");
    }

}

class Program
{
    static void Main(string[] args)
    {
        ShoppingCart cart = new ShoppingCart();
        Product p1 = new Product(1, "Laptop", 1000);
        Product p2 = new Product(2, "Mouse", 50);
        Product p3 = new Product(3, "Keyboard", 80);
        cart.AddProduct(p1);
        cart.AddProduct(p2);
        cart.AddProduct(p3);
        cart.DisplayCart();
        cart.CalaculateTotal();
        cart.RemoveProduct(2);
        cart.DisplayCart();
        cart.CalaculateTotal();
    }
}

