using System;
using System.Collections.Generic;
namespace UserManagement
{
    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public User(string name, string email, string role)
        {
            Name = name;
            Email = email;
            Role = role;
        }
    }
    public class UserManager
    {
        private readonly List<User> _users = new List<User>();

        public void AddUser(User user)
        {
            _users.Add(user);
            PrintAction("added", user);
        }

        public void RemoveUser(User user)
        {
            _users.Remove(user);
            PrintAction("removed", user);
        }
        public void UpdateUser(User user, string newName, string newEmail, string newRole)
        {
            user.Name = newName;
            user.Email = newEmail;
            user.Role = newRole;
            PrintAction("updated", user);
        }
        private void PrintAction(string action, User user)
        {
            Console.WriteLine($"User {action}: {user.Name}, {user.Email}, {user.Role}");
        }
        public void PrintAllUsers()
        {
            Console.WriteLine("Current users:");
            foreach (var user in _users)
            {
                Console.WriteLine($"{user.Name}, {user.Email}, {user.Role}");
            }
        }
    }
    class Program
    {
        static void Main()
        {
            var manager = new UserManager();

            var user1 = new User("Alice", "alice@mail.com", "Admin");
            var user2 = new User("Bob", "bob@mail.com", "User");

            manager.AddUser(user1);
            manager.AddUser(user2);

            manager.PrintAllUsers();

            manager.UpdateUser(user2, "Bobby", "bobby@mail.com", "Admin");

            manager.PrintAllUsers();

            manager.RemoveUser(user1);

            manager.PrintAllUsers();
        }
    }
}