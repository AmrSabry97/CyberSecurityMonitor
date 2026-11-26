
using CyberSecurityMonitor.Models;

namespace CyberSecurityMonitor.Services
{
    public class UserManager
    {
        private List<User> users;
        private int nextId;

        public UserManager(List<User> existingUsers)
        {
            users = existingUsers;
            nextId = users.Count > 0
                ? users.Max(u => u.Id) + 1
                : 1;
        }

        public bool AddUser(string username,
                            string password, string role)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            if (FindUser(username) != null)
                return false;

            User user = new User(
                nextId++, username, password, role);

            users.Add(user);
            return true;
        }

        public bool DeleteUser(string username)
        {
            User? user = FindUser(username);

            if (user == null)
                return false;

            users.Remove(user);
            return true;
        }

        public User? FindUser(string username)
        {
            return users.FirstOrDefault(
                u => u.Username.Equals(
                    username,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<User> GetAllUsers()
        {
            return users;
        }
    }
}
