package self;

public class Program {

    // Parent Exception
    static class ECommerceException extends Exception {
        public ECommerceException(String message) {
            super(message);
        }
    }

    // Child Exceptions
    static class PaymentException extends ECommerceException {
        public PaymentException(String message) {
            super(message);
        }
    }

    static class InventoryException extends ECommerceException {
        public InventoryException(String message) {
            super(message);
        }
    }

    static class ShippingException extends ECommerceException {
        public ShippingException(String message) {
            super(message);
        }
    }

    // Payment
    static void payment(double amount) throws PaymentException {

        if (amount <= 0) {
            throw new PaymentException("Invalid payment amount");
        }

        System.out.println("Payment successful");
    }

    // Inventory
    static void inventory(int quantity) throws InventoryException {

        int stock = 5;

        if (quantity > stock) {
            throw new InventoryException("Insufficient inventory");
        }

        System.out.println("Inventory available");
    }

    // Shipping
    static void shipping(String address) throws ShippingException {

        if (address == null || address.isEmpty()) {
            throw new ShippingException("Invalid shipping address");
        }

        System.out.println("Order shipped");
    }

    public static void main(String[] args) {

        try {

            payment(1000);

            inventory(3);

            shipping("Delhi");

        }
        catch (PaymentException e) {
            System.out.println("Payment Error: " + e.getMessage());
        }
        catch (InventoryException e) {
            System.out.println("Inventory Error: " + e.getMessage());
        }
        catch (ShippingException e) {
            System.out.println("Shipping Error: " + e.getMessage());
        }
    }
}