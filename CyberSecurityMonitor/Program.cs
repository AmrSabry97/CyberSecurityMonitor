
using CyberSecurityMonitor.Models;
using CyberSecurityMonitor.Services;

namespace CyberSecurityMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SecuritySystem system = new SecuritySystem();

            bool running = true;

            Console.WriteLine("==================================");
            Console.WriteLine("   CYBER SECURITY MONITOR");
            Console.WriteLine("==================================");

            while (running)
            {
                Console.WriteLine("\n========== MAIN MENU ==========");
                Console.WriteLine("1. Add New User");
                Console.WriteLine("2. View All Users");
                Console.WriteLine("3. Delete User");
                Console.WriteLine("4. Simulate Login");
                Console.WriteLine("5. View Login Records");
                Console.WriteLine("6. Search Login Records");
                Console.WriteLine("7. View Security Alerts");
                Console.WriteLine("8. Resolve Security Alert");
                Console.WriteLine("9. View System Report");
                Console.WriteLine("0. Save and Exit");

                Console.Write("\nChoose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        AddUser(system);
                        break;

                    case "2":
                        ViewUsers(system);
                        break;

                    case "3":
                        DeleteUser(system);
                        break;

                    case "4":
                        SimulateLogin(system);
                        break;

                    case "5":
                        ViewLogs(system);
                        break;

                    case "6":
                        SearchLogs(system);
                        break;

                    case "7":
                        ViewAlerts(system);
                        break;

                    case "8":
                        ResolveAlert(system);
                        break;

                    case "9":
                        ViewReport(system);
                        break;

                    case "0":
                        system.Save();
                        running = false;
                        Console.WriteLine("Goodbye!");
                        continue;

                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }

                // Automatically save after every operation
                system.Save();
            }
        }

        static void AddUser(SecuritySystem system)
        {
            Console.Write("\nEnter username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Enter password: ");
            string password = Console.ReadLine() ?? "";

            Console.Write("Enter role (Admin/Employee): ");
            string role = Console.ReadLine() ?? "";

            if (role.Equals("Admin",
                StringComparison.OrdinalIgnoreCase))
            {
                role = "Admin";
            }
            else if (role.Equals("Employee",
                StringComparison.OrdinalIgnoreCase))
            {
                role = "Employee";
            }
            else
            {
                Console.WriteLine("Invalid role!");
                return;
            }

            bool result = system.Users.AddUser(
                username, password, role);

            Console.WriteLine(
                result ? "User added successfully!"
                       : "Could not add user. Check the username and password.");
        }

        static void ViewUsers(SecuritySystem system)
        {
            List<User> users = system.Users.GetAllUsers();

            Console.WriteLine("\n========== USERS ==========");

            if (users.Count == 0)
            {
                Console.WriteLine("No users found.");
                return;
            }

            foreach (User user in users)
            {
                user.DisplayInfo();
            }
        }

        static void DeleteUser(SecuritySystem system)
        {
            Console.Write("\nEnter username to delete: ");
            string username = Console.ReadLine() ?? "";

            bool result = system.Users.DeleteUser(username);

            Console.WriteLine(
                result ? "User deleted successfully!"
                       : "User not found.");
        }

        static void SimulateLogin(SecuritySystem system)
        {
            Console.Write("\nEnter username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Enter password: ");
            string password = Console.ReadLine() ?? "";

            system.Login.Login(username, password);
        }

        static void ViewLogs(SecuritySystem system)
        {
            Console.WriteLine("\n========== LOGIN RECORDS ==========");

            system.Logs.DisplayLogs(
                system.Logs.GetAllLogs());
        }

        static void SearchLogs(SecuritySystem system)
        {
            Console.Write("\nEnter username to search: ");
            string username = Console.ReadLine() ?? "";

            List<LoginRecord> results =
                system.Logs.SearchLogs(username);

            Console.WriteLine("\n========== SEARCH RESULTS ==========");

            system.Logs.DisplayLogs(results);
        }

        static void ViewAlerts(SecuritySystem system)
        {
            Console.WriteLine("\n========== SECURITY ALERTS ==========");

            system.Alerts.DisplayAlerts();
        }

        static void ResolveAlert(SecuritySystem system)
        {
            Console.Write("\nEnter alert ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            bool result = system.Alerts.ResolveAlert(id);

            Console.WriteLine(
                result ? "Alert resolved successfully!"
                       : "Alert not found or already resolved.");
        }

        static void ViewReport(SecuritySystem system)
        {
            system.Reports.GenerateReport(
                system.Users.GetAllUsers(),
                system.Logs.GetAllLogs(),
                system.Alerts.GetAllAlerts()
            );
        }
    }
}
