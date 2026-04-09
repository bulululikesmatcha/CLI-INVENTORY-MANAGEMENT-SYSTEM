using System;
using InventorySystem.Services;

namespace InventorySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "CLI Inventory Management System";

            AuthService auth = new AuthService();
            InventoryService inventory = new InventoryService();

            bool loggedIn = auth.Login();

            if (!loggedIn)
                return;

            inventory.CurrentUser = auth.CurrentUser.Username;

            Console.WriteLine();
            Console.WriteLine("  Press any key to continue...");
            Console.ReadKey();

            bool running = true;

            while (running)
            {
                Console.Clear();
                ShowMenu(auth.CurrentUser.Username, auth.CurrentUser.Role);

                Console.Write("  Enter your choice: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice.Trim())
                    {
                        case "1":
                            inventory.AddCategory();
                            break;
                        case "2":
                            inventory.ViewCategories();
                            break;
                        case "3":
                            inventory.AddSupplier();
                            break;
                        case "4":
                            inventory.ViewSuppliers();
                            break;
                        case "5":
                            inventory.AddProduct();
                            break;
                        case "6":
                            inventory.ViewAllProducts();
                            break;
                        case "7":
                            inventory.SearchProduct();
                            break;
                        case "8":
                            inventory.UpdateProduct();
                            break;
                        case "9":
                            inventory.DeleteProduct();
                            break;
                        case "10":
                            inventory.RestockProduct();
                            break;
                        case "11":
                            inventory.DeductStock();
                            break;
                        case "12":
                            inventory.ViewTransactionHistory();
                            break;
                        case "13":
                            inventory.ShowLowStockItems();
                            break;
                        case "14":
                            inventory.ShowTotalInventoryValue();
                            break;
                        case "0":
                            running = false;
                            Console.WriteLine();
                            Console.WriteLine(string.Format("  Goodbye, {0}! See you next time.", auth.CurrentUser.Username));
                            Console.WriteLine();
                            break;
                        default:
                            Console.WriteLine();
                            Console.WriteLine("  [!] Invalid choice. Please enter a number from the menu.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("  [ERROR] An unexpected error occurred: " + ex.Message);
                }

                if (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("  Press any key to go back to the menu...");
                    Console.ReadKey();
                }
            }
        }

        static void ShowMenu(string username, string role)
        {
            Console.WriteLine();
            Console.WriteLine("  ========================================");
            Console.WriteLine("     CLI INVENTORY MANAGEMENT SYSTEM");
            Console.WriteLine("  ========================================");
            Console.WriteLine("  User : " + username + " (" + role + ")");
            Console.WriteLine("  ----------------------------------------");
            Console.WriteLine("  CATEGORIES");
            Console.WriteLine("    [1]  Add Category");
            Console.WriteLine("    [2]  View All Categories");
            Console.WriteLine("  ----------------------------------------");
            Console.WriteLine("  SUPPLIERS");
            Console.WriteLine("    [3]  Add Supplier");
            Console.WriteLine("    [4]  View All Suppliers");
            Console.WriteLine("  ----------------------------------------");
            Console.WriteLine("  PRODUCTS");
            Console.WriteLine("    [5]  Add Product");
            Console.WriteLine("    [6]  View All Products");
            Console.WriteLine("    [7]  Search Product");
            Console.WriteLine("    [8]  Update Product");
            Console.WriteLine("    [9]  Delete Product");
            Console.WriteLine("  ----------------------------------------");
            Console.WriteLine("  STOCK MANAGEMENT");
            Console.WriteLine("    [10] Restock Product");
            Console.WriteLine("    [11] Deduct Stock");
            Console.WriteLine("  ----------------------------------------");
            Console.WriteLine("  REPORTS");
            Console.WriteLine("    [12] Transaction History");
            Console.WriteLine("    [13] Low Stock Items");
            Console.WriteLine("    [14] Total Inventory Value");
            Console.WriteLine("  ----------------------------------------");
            Console.WriteLine("    [0]  Exit");
            Console.WriteLine("  ========================================");
            Console.WriteLine();
        }
    }
}
