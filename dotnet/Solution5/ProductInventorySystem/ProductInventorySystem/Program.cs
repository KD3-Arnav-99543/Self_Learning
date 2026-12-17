using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public int Id {  get; set; }
    public string Name { get; set;  }
    public string Category { get; set;  }
    public decimal Price { get; set;  }

    public int Quantity { get; set; }
}
class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>()
        {
             new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 50000, Quantity = 10 },
            new Product { Id = 2, Name = "Mobile", Category = "Electronics", Price = 20000, Quantity = 15 },
            new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 3000, Quantity = 20 },
            new Product { Id = 4, Name = "Table", Category = "Furniture", Price = 5000, Quantity = 8 },
            new Product { Id = 5, Name = "Headphones", Category = "Electronics", Price = 2000, Quantity = 25 }
        };
        //display all products
        Console.WriteLine("-----Products Inventory------");
        foreach(var p in products)
        {
            Console.WriteLine($"{p.Id} | {p.Name} | {p.Category} | {p.Price} | {p.Quantity}");
        }

        //1.Filter products by price using linq
        Console.WriteLine("\n-----Products above 5000------");


        var result = products.Where(p => p.Price > 5000);
        foreach(var p in result)
        {
            Console.WriteLine($"{p.Name}-{p.Price}");
        }
        //2.GROUP PRODUCTS
        Console.WriteLine("\n-----GROUP BY CATEGORY---------");

        var groupedProducts = products.GroupBy(p => p.Category);

        foreach (var group  in  groupedProducts)
        {
            Console.WriteLine("\nCategory: "+group.Key);
            foreach (var product in group)
                        {
                             Console.WriteLine(product.Name+"-Rs."+product.Price); 
                        }
            
        }
        //Order products using multiple fields

        using System;
        using System.Collections.Generic;
        using System.Linq;

class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // Product List
            List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 50000, Quantity = 10 },
            new Product { Id = 2, Name = "Mobile", Category = "Electronics", Price = 20000, Quantity = 15 },
            new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 3000, Quantity = 20 },
            new Product { Id = 4, Name = "Table", Category = "Furniture", Price = 5000, Quantity = 8 },
            new Product { Id = 5, Name = "Headphones", Category = "Electronics", Price = 2000, Quantity = 25 }
        };

            // Order Products using Multiple Fields
            Console.WriteLine("===== PRODUCTS SORTED BY CATEGORY AND PRICE =====");

            var sortedProducts = products
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.Price);

            foreach (var p in sortedProducts)
            {
                Console.WriteLine(
                    p.Category + " | " + p.Name + " | " + p.Price
                );
            }

            using System;
            using System.Collections.Generic;
            using System.Linq;

class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }

        class Program
        {
            static void Main()
            {
                List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 50000, Quantity = 10 },
            new Product { Id = 2, Name = "Mobile", Category = "Electronics", Price = 20000, Quantity = 15 },
            new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 3000, Quantity = 20 },
            new Product { Id = 4, Name = "Table", Category = "Furniture", Price = 5000, Quantity = 8 },
            new Product { Id = 5, Name = "Headphones", Category = "Electronics", Price = 2000, Quantity = 25 }
        };

                // Aggregate Operations
                decimal totalValue = products.Sum(p => p.Price * p.Quantity);

                decimal averagePrice = products.Average(p => p.Price);

                decimal maxPrice = products.Max(p => p.Price);

                decimal minPrice = products.Min(p => p.Price);

                int totalProducts = products.Count();

                int totalQuantity = products.Sum(p => p.Quantity);

                Console.WriteLine("===== AGGREGATE TOTALS =====");

                Console.WriteLine("Total Inventory Value: " + totalValue);
                Console.WriteLine("Average Price: " + averagePrice);
                Console.WriteLine("Maximum Price: " + maxPrice);
                Console.WriteLine("Minimum Price: " + minPrice);
                Console.WriteLine("Total Products: " + totalProducts);
                Console.WriteLine("Total Quantity: " + totalQuantity);
            }
        }

    }
}





}
}
