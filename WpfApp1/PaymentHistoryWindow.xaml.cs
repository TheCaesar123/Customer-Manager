using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CustomerManager.Models;
using WpfApp1.Models;

namespace CustomerManager
{
    /// <summary>
    /// Interaction logic for PaymentHistoryWindow.xaml
    /// </summary>
    public partial class PaymentHistoryWindow : Window
    {
        private string FileName;

        public PaymentHistoryWindow(string filePath)
        {
            FileName = filePath;
            InitializeComponent();
            LoadHistory();
        }

        private void LoadHistory()
        {
            if (File.Exists(FileName))
                HistoryBox.Text = File.ReadAllText(FileName);
            else
                HistoryBox.Text = "Nema zabeleženih plaćanja.";
        }
        public void LoadHistoryFromFile()
        {
            try
            {
                if (!File.Exists(FileName))
                {
                    HistoryBox.Text = "Nema zabeleženih plaćanja.";
                    return;
                }

                var lines = File.ReadAllLines(FileName);
                var sb = new StringBuilder();

                foreach (var line in lines)
                {
                    try
                    {
                        if (FileName.Contains("placeno_rate"))
                        {
                            var record = JsonSerializer.Deserialize<PaidInstallment>(line);
                            if (record != null)
                            {
                                sb.AppendLine($"👤 Ime i prezime: {record.Ime} {record.Prezime}");
                                sb.AppendLine($"📦 Artikal: {record.Artikal}");
                                sb.AppendLine($"💰 Cena: {record.Cena} RSD");
                                sb.AppendLine($"📅 Datum kupovine: {record.DatumKupovine:dd.MM.yyyy}");
                                sb.AppendLine($"📉 Broj rata: {record.BrojRata}");
                                sb.AppendLine($"✅ Plaćeno rata: {record.PlaceneRate}");
                                sb.AppendLine($"📆 Datum uplate: {record.DatumPlacanja:dd.MM.yyyy HH:mm}");
                                sb.AppendLine($"👨‍💼 Zaposleni: {record.Zaposleni}");
                                sb.AppendLine(new string('-', 40));
                            }
                        }
                        else // fallback na placeno.txt → PaidCustomer
                        {
                            var record = JsonSerializer.Deserialize<PaidCustomer>(line);
                            if (record != null)
                            {
                                sb.AppendLine($"👤 Ime i prezime: {record.Ime} {record.Prezime}");
                                sb.AppendLine($"📅 Datum zaduženja: {record.DatumZaduzenja:dd.MM.yyyy}");
                                sb.AppendLine($"💰 Dug: {record.Dug} RSD");
                                sb.AppendLine($"📆 Datum plaćanja: {record.DatumPlacanja:dd.MM.yyyy HH:mm}");
                                sb.AppendLine($"👨‍💼 Zaposleni: {record.Zaposleni}");
                                sb.AppendLine(new string('-', 40));
                            }
                        }
                    }
                    catch
                    {
                        continue; // ignoriši loše redove
                    }
                }

                HistoryBox.Text = sb.Length > 0 ? sb.ToString() : "Nema zabeleženih plaćanja.";
            }
            catch (Exception ex)
            {
                HistoryBox.Text = $"Greška pri učitavanju istorije:\n{ex.Message}";
            }
        }

        private void ClearHistory(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Da li sigurno želiš da obrišeš istoriju plaćanja?", "Potvrda", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                File.WriteAllText(FileName, string.Empty);
                HistoryBox.Text = "Nema zabeleženih plaćanja.";
            }
        }

        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Escape)
            {
                this.Close();
            }
        }
    }
}
