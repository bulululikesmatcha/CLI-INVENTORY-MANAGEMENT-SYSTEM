namespace InventorySystem.Models
{
    public class User
    {
        public int Id { get; private set; }
        public string Username { get; private set; }
        public string Role { get; private set; }
        private string _password;

        public User(int id, string username, string password, string role)
        {
            Id = id;
            Username = username;
            _password = password;
            Role = role;
        }

        public bool CheckPassword(string input)
        {
            return _password == input;
        }

        public override string ToString()
        {
            return string.Format("  [{0}] {1} | Role: {2}", Id, Username, Role);
        }
    }
}
