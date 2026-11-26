
namespace CyberSecurityMonitor.Models
{
    public class LoginRecord
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsSuccessful { get; set; }
        public string Message { get; set; }

        public LoginRecord()
        {
            Username = "";
            Message = "";
        }

        public LoginRecord(int id, string username,
                           bool isSuccessful, string message)
        {
            Id = id;
            Username = username;
            IsSuccessful = isSuccessful;
            Message = message;
            Timestamp = DateTime.Now;
        }

        public void DisplayInfo()
        {
            string status = IsSuccessful ? "SUCCESS" : "FAILED";

            Console.WriteLine(
                $"[{Timestamp}] {Username} | {status} | {Message}");
        }
    }
}
