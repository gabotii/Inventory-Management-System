using System;
using System.Collections.Generic;
using System.IO;

namespace InventoryApp
{
    // STRUCTURE (Lightweight data grouping)
    struct ProductStats
    {
        public int TotalProducts;
        public int TotalQuantity;
        public decimal InventoryValue;
    }

    // PRODUCT CLASS
    class Product
    {
        public int Id;
        public string Name;
        public int Quantity;
        public decimal Price;

        public Product(int id, string name, int quantity, decimal price)
        {
            Id = id;
            Name = name;
            Quantity = quantity;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Id},{Name},{Quantity},{Price}";
        }
    }

    // INVENTORY MANAGER CLASS
    class InventoryManager
    {
        private List<Product> products = new List<Product>();
        private const string FileName = "inventory.txt";

        // LOAD DATA FROM FILE
        public void LoadFromFile()
        {
            if (!File.Exists(FileName))
                return;

            string[] lines = File.ReadAllLines(FileName);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length == 4)
                {
                    products.Add(new Product(
                        int.Parse(parts[0]),
                        parts[1],
                        int.Parse(parts[2]),
                        decimal.Parse(parts[3])
                    ));
                }
            }
        }

        // SAVE DATA TO FILE
        public void SaveToFile()
        {
            List<string> lines = new List<string>();
            foreach (Product p in products)
            {
                lines.Add(p.ToString());
            }
            File.WriteAllLines(FileName, lines);
        }

        // ADD PRODUCT
        public void AddProduct()
        {
            Console.Write("Enter Product ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            products.Add(new Product(id, name, quantity, price));
            Console.WriteLine("Product added successfully.");
        }

        // DISPLAY INVENTORY
        public void DisplayProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Inventory is empty.");
                return;
            }

            foreach (Product p in products)
            {
                Console.WriteLine($"ID: {p.Id} | Name: {p.Name} | Qty: {p.Quantity} | Price: ${p.Price}");
            }
        }

        // UPDATE PRODUCT
        public void UpdateProduct()
        {
            Console.Write("Enter Product ID to update: ");
            int id = int.Parse(Console.ReadLine());

            Product product = products.Find(p => p.Id == id);
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            Console.Write("Enter new quantity: ");
            product.Quantity = int.Parse(Console.ReadLine());

            Console.Write("Enter new price: ");
            product.Price = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Product updated successfully.");
        }

        // GET STATISTICS
        public ProductStats GetStats()
        {
            ProductStats stats = new ProductStats();
            stats.TotalProducts = products.Count;

            foreach (Product p in products)
            {
                stats.TotalQuantity += p.Quantity;
                stats.InventoryValue += p.Quantity * p.Price;
            }

            return stats;
        }
    }

    // MAIN PROGRAM
    class Program
    {
        static void Main()
        {
            InventoryManager manager = new InventoryManager();
            manager.LoadFromFile();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== Inventory Management System ===");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View Inventory");
                Console.WriteLine("3. Update Product");
                Console.WriteLine("4. View Inventory Statistics");
                Console.WriteLine("5. Save and Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        manager.AddProduct();
                        break;
                    case "2":
                        manager.DisplayProducts();
                        break;
                    case "3":
                        manager.UpdateProduct();
                        break;
                    case "4":
                        ProductStats stats = manager.GetStats();
                        Console.WriteLine($"Total Products: {stats.TotalProducts}");
                        Console.WriteLine($"Total Quantity: {stats.TotalQuantity}");
                        Console.WriteLine($"Total Inventory Value: ${stats.InventoryValue}");
                        break;
                    case "5":
                        manager.SaveToFile();
                        running = false;
                        Console.WriteLine("Inventory saved. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }
    }
}
