
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

using CyberSecurityMonitor.Models;

namespace CyberSecurityMonitor.Data
{
    public class DataManager
    {
        private readonly string folderPath =
            Path.Combine(AppContext.BaseDirectory, "Data");

        private readonly JsonSerializerOptions options =
            new JsonSerializerOptions
            {
                WriteIndented = true
            };

        private List<T> LoadData<T>(string fileName)
        {
            string path = Path.Combine(folderPath, fileName);

            if (!File.Exists(path))
                return new List<T>();

            try
            {
                string json = File.ReadAllText(path);

                return JsonSerializer.Deserialize<List<T>>(json)
                       ?? new List<T>();
            }
            catch (JsonException)
            {
                Console.WriteLine(
                    $"Warning: Could not read {fileName}.");

                return new List<T>();
            }
            catch (IOException)
            {
                Console.WriteLine(
                    $"Warning: Could not access {fileName}.");

                return new List<T>();
            }
        }

        private void SaveData<T>(List<T> data, string fileName)
        {
            Directory.CreateDirectory(folderPath);

            string path = Path.Combine(folderPath, fileName);

            string json = JsonSerializer.Serialize(data, options);

            File.WriteAllText(path, json);
        }

        public List<User> LoadUsers()
        {
            return LoadData<User>("users.json");
        }

        public List<LoginRecord> LoadLogs()
        {
            return LoadData<LoginRecord>("logs.json");
        }

        public List<SecurityAlert> LoadAlerts()
        {
            return LoadData<SecurityAlert>("alerts.json");
        }

        public void SaveAll(
            List<User> users,
            List<LoginRecord> logs,
            List<SecurityAlert> alerts)
        {
            try
            {
                SaveData(users, "users.json");
                SaveData(logs, "logs.json");
                SaveData(alerts, "alerts.json");

                Console.WriteLine("\nData saved successfully.");
            }
            catch (IOException)
            {
                Console.WriteLine("\nError saving data.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("\nPermission denied while saving data.");
            }
        }
    }
}
