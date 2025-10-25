using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CustomerManager.Models;

namespace CustomerManager.Data
{
    public static class InstallmentService
    {
        private static readonly string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CustomerManager");
        private static readonly string path = Path.Combine(folderPath, "rate.txt");

        public static List<InstallmentPurchase> Load()
        {
            Directory.CreateDirectory(folderPath);

            if (!File.Exists(path))
                return new List<InstallmentPurchase>();

            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<InstallmentPurchase>>(json) ?? new List<InstallmentPurchase>();
        }

        public static void Save(List<InstallmentPurchase> data)
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
    }
}
