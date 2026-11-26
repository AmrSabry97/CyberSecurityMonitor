
using CyberSecurityMonitor.Models;
using CyberSecurityMonitor.Data;

namespace CyberSecurityMonitor.Services
{
    public class SecuritySystem
    {
        private DataManager dataManager;

        public UserManager Users { get; private set; }
        public LogManager Logs { get; private set; }
        public AlertManager Alerts { get; private set; }
        public LoginManager Login { get; private set; }
        public ReportManager Reports { get; private set; }

        public SecuritySystem()
        {
            dataManager = new DataManager();

            // Load previously saved information
            List<User> users = dataManager.LoadUsers();
            List<LoginRecord> logs = dataManager.LoadLogs();
            List<SecurityAlert> alerts = dataManager.LoadAlerts();

            // Create managers
            Users = new UserManager(users);
            Logs = new LogManager(logs);
            Alerts = new AlertManager(alerts);

            Login = new LoginManager(
                Users, Logs, Alerts);

            Reports = new ReportManager();
        }

        public void Save()
        {
            dataManager.SaveAll(
                Users.GetAllUsers(),
                Logs.GetAllLogs(),
                Alerts.GetAllAlerts()
            );
        }
    }
}
