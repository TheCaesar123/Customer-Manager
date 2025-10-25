using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using CustomerManager.Models;

namespace CustomerManager.Data
{
    public static class HistoryService
    {
        private static readonly string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CustomerManager");
        private static readonly string paidSingleFile = Path.Combine(folderPath, "placeno.txt");
        private static readonly string paidInstallmentFile = Path.Combine(folderPath, "placeno_rate.txt");

        public static void SaveSinglePayment(PaidCustomer paid)
        {
            Directory.CreateDirectory(folderPath);

            string json = JsonSerializer.Serialize(paid);
            File.AppendAllText(paidSingleFile, json + Environment.NewLine);
        }

        public static void SaveInstallmentPayment(PaidInstallment paid)
        {
            Directory.CreateDirectory(folderPath);

            string json = JsonSerializer.Serialize(paid);
            File.AppendAllText(paidInstallmentFile, json + Environment.NewLine);
        }
        public static List<PaidCustomer> LoadSinglePayments()
        {
            if (!File.Exists(paidSingleFile)) return new List<PaidCustomer>();

            var lines = File.ReadAllLines(paidSingleFile);
            var list = new List<PaidCustomer>();

            foreach (var line in lines)
            {
                try
                {
                    var item = JsonSerializer.Deserialize<PaidCustomer>(line);
                    if (item != null) list.Add(item);
                }
                catch { /* Ignoriši loš unos */ }
            }

            return list;
        }

        public static List<PaidInstallment> LoadInstallmentPayments()
        {
            if (!File.Exists(paidInstallmentFile)) return new List<PaidInstallment>();

            var lines = File.ReadAllLines(paidInstallmentFile);
            var list = new List<PaidInstallment>();

            foreach (var line in lines)
            {
                try
                {
                    var item = JsonSerializer.Deserialize<PaidInstallment>(line);
                    if (item != null) list.Add(item);
                }
                catch { /* Ignoriši loš unos */ }
            }

            return list;
        }
    }
}
