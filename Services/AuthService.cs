using System;
using System.Collections.Generic;
using InventorySystem.Models;

namespace InventorySystem.Services
{
    public class AuthService
    {
        private List<User> _users;
        private int _idCounter;
        private User _currentUser;

        public User CurrentUser
        {
            get { return _currentUser; }
            private set { _currentUser = value; }
        }

        public AuthService()
        {
            _users = new List<User>();
            _idCounter = 1;

            _users.Add(new User(_idCounter++, "admin", "admin123", "Admin"));
            _users.Add(new User(_idCounter++, "staff1", "staff123", "Staff"));
        }

        public bool Login()
        {
            Console.WriteLine();
            Console.WriteLine("  ========================================");
            Console.WriteLine("     CLI INVENTORY MANAGEMENT SYSTEM");
            Console.WriteLine("  ========================================");
            Console.WriteLine();

            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    Console.Write("  Username: ");
                    string username = Console.ReadLine();

                    Console.Write("  Password: ");
                    string password = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("  [!] Username and password cannot be empty.");
                        Console.WriteLine();
                        continue;
                    }

                    User found = FindUser(username, password);

                    if (found != null)
                    {
                        CurrentUser = found;
                        Console.WriteLine();
                        Console.WriteLine(string.Format("  [OK] Welcome, {0}! Logged in as {1}.", found.Username, found.Role));
                        return true;
                    }

                    Console.WriteLine(string.Format("  [!] Wrong username or password. Attempt {0} of 3.", attempt));
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("  [ERROR] Login error: " + ex.Message);
                }
            }

            Console.WriteLine("  [!] Too many failed attempts. Exiting.");
            return false;
        }

        private User FindUser(string username, string password)
        {
            foreach (User user in _users)
            {
                if (user.Username == username && user.CheckPassword(password))
                    return user;
            }
            return null;
        }
    }
}
