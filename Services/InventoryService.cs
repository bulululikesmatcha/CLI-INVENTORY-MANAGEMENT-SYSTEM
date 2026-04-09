using System;
using System.Collections.Generic;
using InventorySystem.Models;

namespace InventorySystem.Services
{
    public class InventoryService
    {
        private List<Product> _products;
        private List<Category> _categories;
        private List<Supplier> _suppliers;
        private List<TransactionRecord> _transactions;

        private int _productIdCounter;
        private int _categoryIdCounter;
        private int _supplierIdCounter;
        private int _transactionIdCounter;

        private string _currentUser;

        public string CurrentUser
        {
            get { return _currentUser; }
            set { _currentUser = value; }
        }

        public InventoryService()
        {
            _products = new List<Product>();
            _categories = new List<Category>();
            _suppliers = new List<Supplier>();
            _transactions = new List<TransactionRecord>();

            _productIdCounter = 1;
            _categoryIdCounter = 1;
            _supplierIdCounter = 1;
            _transactionIdCounter = 1;
        }

        // ==================== CATEGORIES ====================

        public void AddCategory()
        {
            PrintHeader("Add Category");

            try
            {
                Console.Write("  Category Name: ");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("  [!] Category name cannot be empty.");
                    return;
                }

                Category category = new Category(_categoryIdCounter++, name.Trim());
                _categories.Add(category);

                LogTransaction("Add Category", "Category: " + name.Trim());

                Console.WriteLine();
                Console.WriteLine("  [OK] Category \"" + name.Trim() + "\" added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("  [ERROR] Failed to add category: " + ex.Message);
            }
        }

        public void ViewCategories()
        {
            PrintHeader("All Categories");

            if (_categories.Count == 0)
            {
                Console.WriteLine("  No categories found.");
                return;
            }

            foreach (Category c in _categories)
                Console.WriteLine(c.ToString());
        }

        private Category GetCategoryById(int id)
        {
            foreach (Category c in _categories)
                if (c.Id == id) return c;
            return null;
        }

        // ==================== SUPPLIERS ====================

        public void AddSupplier()
        {
            PrintHeader("Add Supplier");

            try
            {
                Console.Write("  Supplier Name: ");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("  [!] Supplier name cannot be empty.");
                    return;
                }

                Console.Write("  Contact Number: ");
                string contact = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(contact))
                {
                    Console.WriteLine("  [!] Contact number cannot be empty.");
                    return;
                }

                Console.Write("  Email: ");
                string email = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(email))
                {
                    Console.WriteLine("  [!] Email cannot be empty.");
                    return;
                }

                Supplier supplier = new Supplier(_supplierIdCounter++, name.Trim(), contact.Trim(), email.Trim());
                _suppliers.Add(supplier);

                LogTransaction("Add Supplier", "Supplier: " + name.Trim());

                Console.WriteLine();
                Console.WriteLine("  [OK] Supplier \"" + name.Trim() + "\" added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("  [ERROR] Failed to add supplier: " + ex.Message);
            }
        }

        public void ViewSuppliers()
        {
            PrintHeader("All Suppliers");

            if (_suppliers.Count == 0)
            {
                Console.WriteLine("  No suppliers found.");
                return;
            }

            foreach (Supplier s in _suppliers)
                Console.WriteLine(s.ToString());
        }

        private Supplier GetSupplierById(int id)
        {
            foreach (Supplier s in _suppliers)
                if (s.Id == id) return s;
            return null;
        }

        // ==================== PRODUCTS ====================

        public void AddProduct()
        {
            PrintHeader("Add Product");

            try
            {
                if (_categories.Count == 0)
                {
                    Console.WriteLine("  [!] No categories available. Please add a category first.");
                    return;
                }

                if (_suppliers.Count == 0)
                {
                    Console.WriteLine("  [!] No suppliers available. Please add a supplier first.");
                    return;
                }

                ViewCategories();
                Console.WriteLine();
                Console.Write("  Enter Category ID: ");
                int categoryId;
                if (!int.TryParse(Console.ReadLine(), out categoryId))
                {
                    Console.WriteLine("  [!] Invalid Category ID.");
                    return;
                }

                if (GetCategoryById(categoryId) == null)
                {
                    Console.WriteLine("  [!] Category not found.");
                    return;
                }

                Console.WriteLine();
                ViewSuppliers();
                Console.WriteLine();
                Console.Write("  Enter Supplier ID: ");
                int supplierId;
                if (!int.TryParse(Console.ReadLine(), out supplierId))
                {
                    Console.WriteLine("  [!] Invalid Supplier ID.");
                    return;
                }

                if (GetSupplierById(supplierId) == null)
                {
                    Console.WriteLine("  [!] Supplier not found.");
                    return;
                }

                Console.Write("  Product Name: ");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("  [!] Product name cannot be empty.");
                    return;
                }

                Console.Write("  Price: ");
                double price;
                if (!double.TryParse(Console.ReadLine(), out price) || price <= 0)
                {
                    Console.WriteLine("  [!] Invalid price. Must be greater than 0.");
                    return;
                }

                Console.Write("  Initial Stock: ");
                int stock;
                if (!int.TryParse(Console.ReadLine(), out stock) || stock < 0)
                {
                    Console.WriteLine("  [!] Invalid stock. Must be 0 or more.");
                    return;
                }

                Console.Write("  Low Stock Threshold: ");
                int threshold;
                if (!int.TryParse(Console.ReadLine(), out threshold) || threshold < 1)
                {
                    Console.WriteLine("  [!] Invalid threshold. Must be at least 1.");
                    return;
                }

                Product product = new Product(_productIdCounter++, name.Trim(), price, stock, categoryId, supplierId, threshold);
                _products.Add(product);

                LogTransaction("Add Product", "Product: " + name.Trim() + ", Price: " + price.ToString("C") + ", Stock: " + stock);

                Console.WriteLine();
                Console.WriteLine("  [OK] Product \"" + name.Trim() + "\" added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("  [ERROR] Failed to add product: " + ex.Message);
            }
        }

        public void ViewAllProducts()
        {
            PrintHeader("All Products");

            if (_products.Count == 0)
            {
                Console.WriteLine("  No products found.");
                return;
            }

            PrintLine();

            foreach (Product p in _products)
            {
                Category cat = GetCategoryById(p.CategoryId);
                Supplier sup = GetSupplierById(p.SupplierId);

                Console.WriteLine(string.Format("  [{0}] {1}", p.Id, p.Name));
                Console.WriteLine(string.Format("      Price     : {0:C}", p.Price));
                Console.WriteLine(string.Format("      Stock     : {0}", p.Stock));
                Console.WriteLine(string.Format("      Threshold : {0}", p.LowStockThreshold));
                Console.WriteLine(string.Format("      Category  : {0}", cat != null ? cat.Name : "N/A"));
                Console.WriteLine(string.Format("      Supplier  : {0}", sup != null ? sup.Name : "N/A"));

                if (p.IsLowStock())
                    Console.WriteLine("      [!] LOW STOCK WARNING");

                PrintLine();
            }
        }

        public void SearchProduct()
        {
            PrintHeader("Search Product");

            try
            {
                Console.Write("  Enter product name to search: ");
                string keyword = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(keyword))
                {
                    Console.WriteLine("  [!] Search keyword cannot be empty.");
                    return;
                }

                List<Product> results = new List<Product>();
                foreach (Product p in _products)
                {
                    if (p.Name.IndexOf(keyword.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                        results.Add(p);
                }

                if (results.Count == 0)
                {
                    Console.WriteLine("  No products matched your search.");
                    return;
                }

                Console.WriteLine(string.Format("  Found {0} result(s):", results.Count));
                Console.WriteLine();

                foreach (Product p in results)
                    Console.WriteLine(p.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine("  [ERROR] Search failed: " + ex.Message);
            }
        }

        public void UpdateProduct()
        {
            PrintHeader("Update Product");

            try
            {
                if (_products.Count == 0)
                {
                    Console.WriteLine("  No products available to update.");
                    return;
                }

                ViewAllProducts();

                Console.Write("  Enter Product ID to update: ");
                int id;
                if (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.WriteLine("  [!] Invalid ID.");
                    return;
                }

                Product product = GetProductById(id);

                if (product == null)
                {
                    Console.WriteLine("  [!] Product not found.");
                    return;
                }

                string oldName = product.Name;
                double oldPrice = product.Price;
                int oldThreshold = product.LowStockThreshold;

                Console.WriteLine();
                Console.WriteLine("  Leave blank to keep the current value.");
                Console.WriteLine();

                Console.Write(string.Format("  Name [{0}]: ", product.Name));
                string newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                    product.UpdateName(newName.Trim());

                Console.Write(string.Format("  Price [{0:C}]: ", product.Price));
                string priceInput = Console.ReadLine();
                double newPrice;
                if (!string.IsNullOrWhiteSpace(priceInput))
                {
                    if (double.TryParse(priceInput, out newPrice) && newPrice > 0)
                        product.UpdatePrice(newPrice);
                    else
                        Console.WriteLine("  [!] Invalid price, keeping original.");
                }

                Console.Write(string.Format("  Low Stock Threshold [{0}]: ", product.LowStockThreshold));
                string thresholdInput = Console.ReadLine();
                int newThreshold;
                if (!string.IsNullOrWhiteSpace(thresholdInput))
                {
                    if (int.TryParse(thresholdInput, out newThreshold) && newThreshold > 0)
                        product.UpdateThreshold(newThreshold);
                    else
                        Console.WriteLine("  [!] Invalid threshold, keeping original.");
                }

                LogTransaction("Update Product",
                    string.Format("Product ID {0}: Name: {1} -> {2}, Price: {3:C} -> {4:C}, Threshold: {5} -> {6}",
                        product.Id, oldName, product.Name, oldPrice, product.Price, oldThreshold, product.LowStockThreshold));

                Console.WriteLine();
                Console.WriteLine("  [OK] Product updated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("  [ERROR] Failed to update product: " + ex.Message);
            }
        }

        public void DeleteProduct()
        {
            PrintHeader("Delete Product");

            try
            {
                if (_products.Count == 0)
                {
                    Console.WriteLine("  No products available to delete.");
                    return;
                }

                ViewAllProducts();

                Console.Write("  Enter Product ID to delete: ");
                int id;
                if (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.WriteLine("  [!] Invalid ID.");
                    return;
                }

                Product product = GetProductById(id);

                if (product == null)
                {
                    Console.WriteLine("  [!] Product not found.");
                    return;
                }

                Console.WriteLine(string.Format("  Product: {0}", product.Name));
                Console.Write("  Are you sure you want to delete this product? (yes / no): ");
                string confirm = Console.ReadLine();

                if (confirm != null && confirm.Trim().ToLower() == "yes")
                {
                    string deletedName = product.Name;
                    _products.Remove(product);

                    LogTransaction("Delete Product", "Product: " + deletedName);

                    Console.WriteLine("  [OK] Product deleted successfully.");
                }
                else
                {
                    Console.WriteLine("  Delete cancelled.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("  [ERROR] Failed to delete product: " + ex.Message);
            }
        }

        // ==================== STOCK ====================

        public void RestockProduct()
        {
            PrintHeader("Restock Product");

            try
            {
                if (_products.Count == 0)
                {
                    Console.WriteLine("  No products available.");
                    return;
                }

                ViewAllProducts();

                Console.Write("  Enter Product ID: ");
                int id;
                if (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.WriteLine("  [!] Invalid ID.");
                    return;
                }

                Product product = GetProductById(id);

                if (product == null)
                {
                    Console.WriteLine("  [!] Product not found.");
                    return;
                }

                Console.WriteLine(string.Format("  Product : {0}", product.Name));
                Console.WriteLine(string.Format("  Stock   : {0}", product.Stock));
                Console.Write("  Quantity to add: ");

                int quantity;
                if (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
                {
                    Console.WriteLine("  [!] Invalid quantity. Must be greater than 0.");
                    return;
                }

                int oldStock = product.Stock;
                product.AddStock(quantity);

                LogTransaction("Restock",
                    string.Format("Product: {0}, Stock: {1} -> {2}", product.Name, oldStock, product.Stock));

                Console.WriteLine();
                Console.WriteLine(string.Format("  [OK] Restocked \"{0}\". New stock: {1}", product.Name, product.Stock));
            }
            catch (Exception ex)
            {
                Console.WriteLine("  [ERROR] Failed to restock: " + ex.Message);
            }
        }

        public void DeductStock()
        {
            PrintHeader("Deduct Stock");

            try
            {
                if (_products.Count == 0)
                {
                    Console.WriteLine("  No products available.");
                    return;
                }

                ViewAllProducts();

                Console.Write("  Enter Product ID: ");
                int id;
                if (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.WriteLine("  [!] Invalid ID.");
                    return;
                }

                Product product = GetProductById(id);

                if (product == null)
                {
                    Console.WriteLine("  [!] Product not found.");
                    return;
                }

                Console.WriteLine(string.Format("  Product : {0}", product.Name));
                Console.WriteLine(string.Format("  Stock   : {0}", product.Stock));
                Console.Write("  Quantity to deduct: ");

                int quantity;
                if (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
                {
                    Console.WriteLine("  [!] Invalid quantity. Must be greater than 0.");
                    return;
                }

                if (quantity > product.Stock)
                {
                    Console.WriteLine("  [!] Not enough stock. Available: " + product.Stock);
                    return;
                }

                int oldStock = product.Stock;
                product.DeductStock(quantity);

                LogTransaction("Deduct Stock",
                    string.Format("Product: {0}, Stock: {1} -> {2}", product.Name, oldStock, product.Stock));

                Console.WriteLine();
                Console.WriteLine(string.Format("  [OK] Deducted {0} from \"{1}\". New stock: {2}", quantity, product.Name, product.Stock));

                if (product.IsLowStock())
                    Console.WriteLine("  [!] Warning: This product is now low on stock!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("  [ERROR] Failed to deduct stock: " + ex.Message);
            }
        }

        // ==================== REPORTS ====================

        public void ViewTransactionHistory()
        {
            PrintHeader("Transaction History");

            if (_transactions.Count == 0)
            {
                Console.WriteLine("  No transactions recorded yet.");
                return;
            }

            foreach (TransactionRecord t in _transactions)
                Console.WriteLine(t.ToString());
        }

        public void ShowLowStockItems()
        {
            PrintHeader("Low Stock Items");

            bool found = false;

            foreach (Product p in _products)
            {
                if (p.IsLowStock())
                {
                    Console.WriteLine(string.Format("  [!] {0} | Stock: {1} | Threshold: {2}", p.Name, p.Stock, p.LowStockThreshold));
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("  All products are sufficiently stocked.");
        }

        public void ShowTotalInventoryValue()
        {
            PrintHeader("Total Inventory Value");

            if (_products.Count == 0)
            {
                Console.WriteLine("  No products in inventory.");
                return;
            }

            double total = 0;

            PrintLine();
            foreach (Product p in _products)
            {
                double value = p.GetTotalValue();
                Console.WriteLine(string.Format("  {0,-25} {1,5} x {2,10:C} = {3,12:C}", p.Name, p.Stock, p.Price, value));
                total += value;
            }

            PrintLine();
            Console.WriteLine(string.Format("  {0,-25} {1,30:C}", "TOTAL", total));
            PrintLine();
        }

        // ==================== PRIVATE HELPERS ====================

        private Product GetProductById(int id)
        {
            foreach (Product p in _products)
                if (p.Id == id) return p;
            return null;
        }

        private void LogTransaction(string action, string details)
        {
            TransactionRecord record = new TransactionRecord(_transactionIdCounter++, action, details, _currentUser);
            _transactions.Add(record);
        }

        private void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.WriteLine("  === " + title + " ===");
            Console.WriteLine();
        }

        private void PrintLine()
        {
            Console.WriteLine("  ----------------------------------------");
        }
    }
}
