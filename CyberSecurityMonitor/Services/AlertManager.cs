
using CyberSecurityMonitor.Models;

namespace CyberSecurityMonitor.Services
{
    public class AlertManager
    {
        private List<SecurityAlert> alerts;
        private int nextId;

        public AlertManager(List<SecurityAlert> existingAlerts)
        {
            alerts = existingAlerts;
            nextId = alerts.Count > 0
                ? alerts.Max(a => a.Id) + 1
                : 1;
        }

        public void GenerateAlert(string username)
        {
            SecurityAlert alert = new SecurityAlert(
                nextId++,
                username,
                "3 consecutive failed login attempts!",
                AlertSeverity.High
            );

            alerts.Add(alert);

            Console.WriteLine("\n!!! SECURITY ALERT GENERATED !!!");
            alert.DisplayInfo();
        }

        public List<SecurityAlert> GetAllAlerts()
        {
            return alerts;
        }

        public bool ResolveAlert(int id)
        {
            SecurityAlert? alert =
                alerts.FirstOrDefault(a => a.Id == id);

            if (alert == null || alert.IsResolved)
                return false;

            alert.IsResolved = true;
            return true;
        }

        public void DisplayAlerts()
        {
            if (alerts.Count == 0)
            {
                Console.WriteLine("No security alerts.");
                return;
            }

            foreach (SecurityAlert alert in alerts)
            {
                alert.DisplayInfo();
            }
        }
    }
}
