namespace InventorySystem.Models
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public double Price { get; private set; }
        public int Stock { get; private set; }
        public int LowStockThreshold { get; private set; }
        public int CategoryId { get; private set; }
        public int SupplierId { get; private set; }

        public Product(int id, string name, double price, int stock, int categoryId, int supplierId, int lowStockThreshold)
        {
            Id = id;
            Name = name;
            Price = price;
            Stock = stock;
            CategoryId = categoryId;
            SupplierId = supplierId;
            LowStockThreshold = lowStockThreshold;
        }

        public void UpdateName(string name)
        {
            Name = name;
        }

        public void UpdatePrice(double price)
        {
            Price = price;
        }

        public void UpdateThreshold(int threshold)
        {
            LowStockThreshold = threshold;
        }

        public void AddStock(int quantity)
        {
            Stock += quantity;
        }

        public void DeductStock(int quantity)
        {
            Stock -= quantity;
        }

        public bool IsLowStock()
        {
            return Stock <= LowStockThreshold;
        }

        public double GetTotalValue()
        {
            return Price * Stock;
        }

        public override string ToString()
        {
            return string.Format("  [{0}] {1} | Price: {2:C} | Stock: {3}", Id, Name, Price, Stock);
        }
    }
}
