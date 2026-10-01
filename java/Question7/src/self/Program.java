package self;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.Map;
import java.util.Scanner;

public class Program {

    public static void main(String[] args) {

        Scanner sc = new Scanner(System.in);

        // Product ID -> Product Name
        HashMap<Integer, String> products = new HashMap<>();

        // Order history
        ArrayList<String> orderHistory = new ArrayList<>();

        int choice;

        while ((choice = menuList(sc)) != 0) {

            switch (choice) {

            case 1:
                System.out.print("Enter Product ID: ");
                int id = sc.nextInt();

                System.out.print("Enter Product Name: ");
                String name = sc.next();

                products.put(id, name);
                System.out.println("Product added.");
                break;

            case 2:
                System.out.println("\nProducts:");

                for (Map.Entry<Integer, String> entry : products.entrySet()) {
                    System.out.println(entry.getKey() + " : " + entry.getValue());
                }
                break;

            case 3:
                System.out.print("Enter Product ID to add to cart: ");
                int productId = sc.nextInt();

                if (products.containsKey(productId)) {

                    String product = products.get(productId);

                    orderHistory.add(product);

                    System.out.println(product + " added to cart.");

                } else {
                    System.out.println("Product not found.");
                }
                break;

            case 4:
                System.out.println("\nOrder History:");

                for (String order : orderHistory) {
                    System.out.println(order);
                }
                break;

            case 5:
                System.out.print("Enter Product ID to remove: ");
                int removeId = sc.nextInt();

                if (products.containsKey(removeId)) {
                    products.remove(removeId);
                    System.out.println("Product removed.");
                } else {
                    System.out.println("Product not found.");
                }
                break;

            default:
                System.out.println("Invalid choice!");
            }
        }

        sc.close();
    }

    public static int menuList(Scanner sc) {

        System.out.println("\n===== SHOPPING CART =====");
        System.out.println("0. Exit");
        System.out.println("1. Add Product");
        System.out.println("2. Display Products");
        System.out.println("3. Add Product to Cart");
        System.out.println("4. Display Order History");
        System.out.println("5. Remove Product");

        System.out.print("Enter choice: ");

        return sc.nextInt();
    }
}