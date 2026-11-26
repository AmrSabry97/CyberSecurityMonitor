
using CyberSecurityMonitor.Models;

namespace CyberSecurityMonitor.Services
{
    public class LoginManager
    {
        private UserManager userManager;
        private LogManager logManager;
        private AlertManager alertManager;

        private Dictionary<string, int> failedAttempts;

        public LoginManager(
            UserManager users,
            LogManager logs,
            AlertManager alerts)
        {
            userManager = users;
            logManager = logs;
            alertManager = alerts;

            failedAttempts =
                new Dictionary<string, int>(
                    StringComparer.OrdinalIgnoreCase);
        }

        public bool Login(string username, string password)
        {
            User? user = userManager.FindUser(username);

            if (user != null &&
                user.IsActive &&
                user.Password == password)
            {
                Console.WriteLine("\nLogin successful!");

                logManager.AddLog(
                    username, true, "Login successful");

                failedAttempts.Remove(username);

                return true;
            }

            Console.WriteLine("\nLogin failed!");

            logManager.AddLog(
                username, false, "Invalid credentials or inactive account");

            if (!failedAttempts.ContainsKey(username))
                failedAttempts[username] = 0;

            failedAttempts[username]++;

            Console.WriteLine(
                $"Failed attempts: {failedAttempts[username]}");

            if (failedAttempts[username] == 3)
            {
                alertManager.GenerateAlert(username);
            }

            return false;
        }
    }
}
