
using CyberSecurityMonitor.Models;

namespace CyberSecurityMonitor.Services
{
    public class LogManager
    {
        private List<LoginRecord> logs;
        private int nextId;

        public LogManager(List<LoginRecord> existingLogs)
        {
            logs = existingLogs;
            nextId = logs.Count > 0
                ? logs.Max(l => l.Id) + 1
                : 1;
        }

        public void AddLog(string username,
                           bool success, string message)
        {
            LoginRecord record = new LoginRecord(
                nextId++, username, success, message);

            logs.Add(record);
        }

        public List<LoginRecord> GetAllLogs()
        {
            return logs;
        }

        public List<LoginRecord> SearchLogs(string username)
        {
            return logs.Where(
                l => l.Username.Equals(
                    username,
                    StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        public void DisplayLogs(List<LoginRecord> records)
        {
            if (records.Count == 0)
            {
                Console.WriteLine("No records found.");
                return;
            }

            foreach (LoginRecord record in records)
            {
                record.DisplayInfo();
            }
        }
    }
}
