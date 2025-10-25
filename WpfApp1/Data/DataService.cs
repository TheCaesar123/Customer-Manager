using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WpfApp1.Models;

namespace CustomerManager.Data
{
    public static class DataService
    {
        private static string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CustomerManager");
        private static string path = Path.Combine(folderPath, "musterije.txt");

        public static List<Customer> Load()
        {
            Directory.CreateDirectory(folderPath); // napravi folder ako ne postoji

            if (!File.Exists(path))
                return new List<Customer>(); // vraćamo praznu listu ako fajl ne postoji

            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Customer>>(json) ?? new List<Customer>();
        }

        public static void Save(List<Customer> customers)
        {
            var json = JsonSerializer.Serialize(customers, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
    }
}
