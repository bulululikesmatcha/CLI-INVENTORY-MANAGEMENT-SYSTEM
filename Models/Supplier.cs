namespace InventorySystem.Models
{
    public class Supplier
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string ContactNumber { get; private set; }
        public string Email { get; private set; }

        public Supplier(int id, string name, string contactNumber, string email)
        {
            Id = id;
            Name = name;
            ContactNumber = contactNumber;
            Email = email;
        }

        public void UpdateName(string name)
        {
            Name = name;
        }

        public void UpdateContact(string contactNumber)
        {
            ContactNumber = contactNumber;
        }

        public void UpdateEmail(string email)
        {
            Email = email;
        }

        public override string ToString()
        {
            return string.Format("  [{0}] {1} | Contact: {2} | Email: {3}", Id, Name, ContactNumber, Email);
        }
    }
}
