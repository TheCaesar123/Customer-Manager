using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CustomerManager.Data;

namespace CustomerManager
{
    /// <summary>
    /// Interaction logic for PaymentHistoryPerCustomerWindow.xaml
    /// </summary>
    public partial class PaymentHistoryPerCustomerWindow : Window
    {
        public PaymentHistoryPerCustomerWindow(List<InstallmentPayment> uplate)
        {
            InitializeComponent();
            PrikaziUplate(uplate);
        }

        private void PrikaziUplate(List<InstallmentPayment> uplate)
        {
            if (uplate == null || uplate.Count == 0)
            {
                HistoryText.Text = "Nema zabeleženih uplata.";
                return;
            }

            var sb = new StringBuilder();

            foreach (var u in uplate)
            {
                sb.AppendLine($"📅 Datum uplate: {u.DatumUplate:dd.MM.yyyy HH:mm}");
                sb.AppendLine($"💰 Iznos: {u.IznosUplate} RSD");
                sb.AppendLine($"👤 Zaposleni: {u.Zaposleni}");
                sb.AppendLine(new string('-', 40));
            }

            HistoryText.Text = sb.ToString();
        }
        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                this.Close();
            }
        }
    }
}
