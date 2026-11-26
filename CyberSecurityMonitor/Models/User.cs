
namespace CyberSecurityMonitor.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }

        public User()
        {
            Username = "";
            Password = "";
            Role = "Employee";
            IsActive = true;
        }

        public User(int id, string username,
                    string password, string role)
        {
            Id = id;
            Username = username;
            Password = password;
            Role = role;
            IsActive = true;
        }

        public void DisplayInfo()
        {
            Console.WriteLine(
                $"ID: {Id} | Username: {Username} | " +
                $"Role: {Role} | Active: {IsActive}");
        }
    }
}
