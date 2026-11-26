
namespace CyberSecurityMonitor.Models
{
    public enum AlertSeverity
    {
        Low,
        Medium,
        High,
        Critical
    }

    public class SecurityAlert
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Message { get; set; }
        public AlertSeverity Severity { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsResolved { get; set; }

        public SecurityAlert()
        {
            Username = "";
            Message = "";
        }

        public SecurityAlert(int id, string username,
                             string message, AlertSeverity severity)
        {
            Id = id;
            Username = username;
            Message = message;
            Severity = severity;
            CreatedAt = DateTime.Now;
            IsResolved = false;
        }

        public void DisplayInfo()
        {
            Console.WriteLine(
                $"Alert #{Id} | {Username} | {Severity} | " +
                $"{Message} | Resolved: {IsResolved}");
        }
    }
}
