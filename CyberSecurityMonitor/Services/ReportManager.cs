
using CyberSecurityMonitor.Models;

namespace CyberSecurityMonitor.Services
{
    public class ReportManager
    {
        public void GenerateReport(
            List<User> users,
            List<LoginRecord> logs,
            List<SecurityAlert> alerts)
        {
            int successful = logs.Count(
                l => l.IsSuccessful);

            int failed = logs.Count(
                l => !l.IsSuccessful);

            int activeAlerts = alerts.Count(
                a => !a.IsResolved);

            Console.WriteLine("\n========== SYSTEM REPORT ==========");

            Console.WriteLine(
                $"Total Users: {users.Count}");

            Console.WriteLine(
                $"Total Login Attempts: {logs.Count}");

            Console.WriteLine(
                $"Successful Logins: {successful}");

            Console.WriteLine(
                $"Failed Logins: {failed}");

            Console.WriteLine(
                $"Total Alerts: {alerts.Count}");

            Console.WriteLine(
                $"Active Alerts: {activeAlerts}");

            Console.WriteLine("===================================");
        }
    }
}
