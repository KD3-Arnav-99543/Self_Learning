
using System;

// Common Parent Exception
class CustomException : Exception
{
    public CustomException(string message) : base(message)
    {
    }
}

// Payment Exception
class PaymentException : CustomException
{
    public PaymentException(string message) : base(message)
    {
    }
}

// Inventory Exception
class InventoryException : CustomException
{
    public InventoryException(string message) : base(message)
    {
    }
}

// Validation Exception
class ValidationException : CustomException
{
    public ValidationException(string message) : base(message)
    {
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Simulating different errors
            throw new PaymentException("Payment Failed!");
        }
        catch (PaymentException ex)
        {
            Console.WriteLine("Payment Error: " + ex.Message);
        }

        try
        {
            throw new InventoryException("Product is out of stock!");
        }
        catch (InventoryException ex)
        {
            Console.WriteLine("Inventory Error: " + ex.Message);
        }

        try
        {
            throw new ValidationException("Invalid user input!");
        }
        catch (ValidationException ex)
        {
            Console.WriteLine("Validation Error: " + ex.Message);
        }
    }
}

