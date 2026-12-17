
using System;

// Base custom exception
class ApplicationException : Exception
{
    public ApplicationException(string message) : base(message)
    {
    }
}

// Payment Exception
class PaymentException : ApplicationException
{
    public PaymentException(string message) : base(message)
    {
    }
}

// Inventory Exception
class InventoryException : ApplicationException
{
    public InventoryException(string message) : base(message)
    {
    }
}

// Validation Exception
class ValidationException : ApplicationException
{
    public ValidationException(string message) : base(message)
    {
    }
}

class Program
{
    static void ProcessPayment()
    {
        throw new PaymentException("Payment failed!");
    }

    static void CheckInventory()
    {
        throw new InventoryException("Product is out of stock!");
    }

    static void ValidateUser()
    {
        throw new ValidationException("Invalid user details!");
    }

    static void Main()
    {
        try
        {
            ProcessPayment();
        }
        catch (PaymentException ex)
        {
            Console.WriteLine("Payment Error: " + ex.Message);
        }

        try
        {
            CheckInventory();
        }
        catch (InventoryException ex)
        {
            Console.WriteLine("Inventory Error: " + ex.Message);
        }

        try
        {
            ValidateUser();
        }
        catch (ValidationException ex)
        {
            Console.WriteLine("Validation Error: " + ex.Message);
        }
    }
}
