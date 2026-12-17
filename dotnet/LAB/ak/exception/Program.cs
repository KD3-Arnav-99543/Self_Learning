
using System;

// Base Custom Exception
class ApplicationException : Exception
{
    public ApplicationException(string message)
        : base(message)
    {
    }
}

// Payment Exception
class PaymentException : ApplicationException
{
    public PaymentException(string message)
        : base(message)
    {
    }
}

// Inventory Exception
class InventoryException : ApplicationException
{
    public InventoryException(string message)
        : base(message)
    {
    }
}

// Validation Exception
class ValidationException : ApplicationException
{
    public ValidationException(string message)
        : base(message)
    {
    }
}

class ShoppingService
{
    public void MakePayment(double amount)
    {
        if (amount <= 0)
            throw new PaymentException("Invalid payment amount!");

        Console.WriteLine("Payment successful.");
    }

    public void CheckInventory(int quantity)
    {
        if (quantity <= 0)
            throw new InventoryException("Product is out of stock!");

        Console.WriteLine("Product is available.");
    }

    public void ValidateUser(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("User name cannot be empty!");

        Console.WriteLine("User validation successful.");
    }
}

class Program
{
    static void Main()
    {
        ShoppingService service = new ShoppingService();

        try
        {
            service.MakePayment(-500);
        }
        catch (PaymentException ex)
        {
            Console.WriteLine("Payment Error: " + ex.Message);
        }

        try
        {
            service.CheckInventory(0);
        }
        catch (InventoryException ex)
        {
            Console.WriteLine("Inventory Error: " + ex.Message);
        }

        try
        {
            service.ValidateUser("");
        }
        catch (ValidationException ex)
        {
            Console.WriteLine("Validation Error: " + ex.Message);
        }
    }
}
