namespace InventorySystem.Models
{
    public class Category
    {
        public int Id { get; private set; }
        public string Name { get; private set; }

        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public void UpdateName(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return string.Format("  [{0}] {1}", Id, Name);
        }
    }
}
