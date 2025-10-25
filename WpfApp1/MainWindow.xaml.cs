using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CustomerManager;
using CustomerManager.Data;
using CustomerManager.Models;
using WpfApp1.Models;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Customer> _customers;
        private List<InstallmentPurchase> _installments = new List<InstallmentPurchase>();
        public MainWindow()
        {
            InitializeComponent();
            ImeBox.Focus();
           // this.Icon = new BitmapImage(new Uri("C:/Users/Veljko/source/repos/CustomerManager/WpfApp1/favicon.ico"));
            DatumPicker.SelectedDate = DateTime.Now;
            _customers = DataService.Load();
            _installments = InstallmentService.Load();
            Refresh();
            RefreshInstallments();
        }

        private void AddCustomer(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ImeBox.Text) ||
                string.IsNullOrWhiteSpace(PrezimeBox.Text) ||
                string.IsNullOrWhiteSpace(DugBox.Text) ||
                string.IsNullOrWhiteSpace(BrojBox.Text) ||
                !decimal.TryParse(DugBox.Text, out decimal dug) ||
                !DatumPicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Molimo popunite sva polja ispravno.");
                return;
            }

            var customer = new Customer
            {
                Ime = ImeBox.Text,
                Prezime = PrezimeBox.Text,
                BrojTelefona = BrojBox.Text,
                Dug = dug,
                DatumZaduzenja = DatumPicker.SelectedDate.Value
            };

            _customers.Add(customer);
            DataService.Save(_customers);
            Refresh();

            // Očisti polja
            ImeBox.Text = "";
            PrezimeBox.Text = "";
            BrojBox.Text = "";
            DugBox.Text = "";
            DatumPicker.SelectedDate = DateTime.Now;
        }
        private void AddInstallment(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InstImeBox.Text) ||
                string.IsNullOrWhiteSpace(InstPrezimeBox.Text) ||
                string.IsNullOrWhiteSpace(ArtikalBox.Text) ||
                string.IsNullOrWhiteSpace(InstBrojBox.Text) ||
                !decimal.TryParse(CenaBox.Text, out decimal cena) ||
                !int.TryParse(BrojRataBox.Text, out int brojRata) ||
                !DatumKupovinePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Molimo popunite sva polja ispravno.");
                return;
            }

            var purchase = new InstallmentPurchase
            {
                Ime = InstImeBox.Text,
                Prezime = InstPrezimeBox.Text,
                BrojTelefona = InstBrojBox.Text,
                Artikal = ArtikalBox.Text,
                Cena = cena,
                BrojRata = brojRata,
                DatumKupovine = DatumKupovinePicker.SelectedDate.Value
            };

            _installments.Add(purchase);
            InstallmentService.Save(_installments);

            // Očisti polja
            InstImeBox.Clear();
            InstPrezimeBox.Clear();
            InstBrojBox.Clear();
            ArtikalBox.Clear();
            CenaBox.Clear();
            BrojRataBox.Clear();
            DatumKupovinePicker.SelectedDate = null;

            RefreshInstallments();
        }
        private void RefreshInstallments()
        {
            InstallmentGrid.ItemsSource = null;
            InstallmentGrid.ItemsSource = _installments;
        }
        private void Refresh()
        {
            CustomerGrid.ItemsSource = null;
            CustomerGrid.ItemsSource = _customers;
        }

        public void CustomerGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (CustomerGrid.SelectedItem is Customer selected)
            {
                string iznosInput = Prompt("Unesi iznos novca (pozitivan za uplatu, negativan za povećanje duga):");
                if (!decimal.TryParse(iznosInput, out decimal iznos))
                {
                    MessageBox.Show("Neispravan unos iznosa.");
                    return;
                }

                string zaposlenoIme = Prompt("Unesi ime zaposlenog koji je evidentirao transakciju:");
                if (string.IsNullOrWhiteSpace(zaposlenoIme)) return;

                selected.Dug -= iznos; // Ako je iznos pozitivan, dug se smanjuje; ako je negativan, dug se povećava

                if (selected.Dug < 0)
                {
                    // Ne dozvoli negativan dug, vrati na nulu
                    selected.Dug = 0;
                }

                if (selected.Dug == 0)
                {
                    // Dug je u potpunosti vraćen ili nema duga - briši mušteriju i čuvaj
                    var paid = new PaidCustomer
                    {
                        Ime = selected.Ime,
                        Prezime = selected.Prezime,
                        Dug = 0,
                        DatumZaduzenja = selected.DatumZaduzenja,
                        DatumPlacanja = DateTime.Now,
                        Zaposleni = zaposlenoIme
                    };

                    HistoryService.SaveSinglePayment(paid);
                    _customers.Remove(selected);
                }

                DataService.Save(_customers);
                Refresh();
            }
        }

        public void InstallmentGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (InstallmentGrid.SelectedItem is InstallmentPurchase selected)
            {
                var result = MessageBox.Show("Da li želiš da vidiš istoriju uplata?", "Istorija uplata", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var historyWindow = new PaymentHistoryPerCustomerWindow(selected.Uplate);
                    historyWindow.ShowDialog();
                    return;
                }
                else if (result == MessageBoxResult.Cancel)
                {
                    return; // otkaži sve
                }

                string uplataInput = Prompt("Unesi iznos novca koji je korisnik uplatio:");
                if (!decimal.TryParse(uplataInput, out decimal iznosUplate) || iznosUplate <= 0)
                {
                    MessageBox.Show("Neispravan unos iznosa.");
                    return;
                }

                string zaposlenoIme = Prompt("Unesi ime zaposlenog koji je primio uplatu:");
                if (string.IsNullOrWhiteSpace(zaposlenoIme)) return;

                var novaUplata = new InstallmentPayment
                {
                    Ime = selected.Ime,
                    Prezime = selected.Prezime,
                    Artikal = selected.Artikal,
                    DatumKupovine = selected.DatumKupovine,
                    IznosUplate = iznosUplate,
                    DatumUplate = DateTime.Now,
                    Zaposleni = zaposlenoIme
                };

                selected.Uplate.Add(novaUplata);

                selected.UplacenoUkupno += iznosUplate;

                selected.PlaceneRate = (int)(selected.UplacenoUkupno / selected.IznosRate);

                if (selected.UplacenoUkupno >= selected.Cena)
                {
                    var paid = new PaidInstallment
                    {
                        Ime = selected.Ime,
                        Prezime = selected.Prezime,
                        Artikal = selected.Artikal,
                        Cena = selected.Cena,
                        DatumKupovine = selected.DatumKupovine,
                        BrojRata = selected.BrojRata,
                        PlaceneRate = selected.PlaceneRate,
                        DatumPlacanja = DateTime.Now,
                        Zaposleni = zaposlenoIme
                    };

                    _installments.Remove(selected);
                    HistoryService.SaveInstallmentPayment(paid);
                }

                InstallmentService.Save(_installments);
                RefreshInstallments();
            }
        }

        private void OpenHistory(string filePath)
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Istorija plaćanja nije pronađena.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var historyWindow = new PaymentHistoryWindow(filePath);
            historyWindow.LoadHistoryFromFile();
            historyWindow.ShowDialog();
        }
        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (MyTabControl.SelectedItem is TabItem selectedTab)
            {
                string header = selectedTab.Header.ToString();

                string folderPath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "CustomerManager");

                if (header == "Mušterije")
                {
                    string path = System.IO.Path.Combine(folderPath, "placeno.txt");
                    OpenHistory(path);
                }
                else if (header == "Otplata na rate")
                {
                    string path = System.IO.Path.Combine(folderPath, "placeno_rate.txt");
                    OpenHistory(path);
                }
            }
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedTab = MyTabControl.SelectedItem as TabItem;

            if (selectedTab == null) return;

            if (selectedTab.Header.ToString() == "Mušterije")
                AddCustomer(sender, e); 
            else if (selectedTab.Header.ToString() == "Otplata na rate")
                AddInstallment(sender, e);
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is TabControl tabControl)
            {
                var selectedTab = tabControl.SelectedItem as TabItem;
                if (selectedTab != null)
                {
                    if (selectedTab.Header.ToString() == "Mušterije")
                    {
                        SearchBox.Text = "";
                        DebtPanel.Visibility = Visibility.Visible;
                        InstallmentPanel.Visibility = Visibility.Collapsed;
                    }
                    else if (selectedTab.Header.ToString() == "Otplata na rate")
                    {
                        SearchBox.Text = "";
                        DebtPanel.Visibility = Visibility.Collapsed;
                        InstallmentPanel.Visibility = Visibility.Visible;
                    }
                }
            }
        }
        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string filter = SearchBox.Text.Trim().ToLower();

            if (MyTabControl.SelectedItem is TabItem selectedTab)
            {
                if (selectedTab.Header.ToString() == "Mušterije")
                {
                    var filtered = string.IsNullOrEmpty(filter)
                        ? _customers
                        : _customers.Where(c => c.Ime.ToLower().Contains(filter) || c.Prezime.ToLower().Contains(filter)).ToList();

                    CustomerGrid.ItemsSource = filtered;
                }
                else if (selectedTab.Header.ToString() == "Otplata na rate")
                {
                    var filtered = string.IsNullOrEmpty(filter)
                        ? _installments
                        : _installments.Where(i => i.Ime.ToLower().Contains(filter) || i.Prezime.ToLower().Contains(filter)).ToList();

                    InstallmentGrid.ItemsSource = filtered;
                }
            }
        }


        public static string Prompt(string text)
        {
            var window = new Window
            {
                Title = "Unos",
                Width = 600,
                Height = 250,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = 18,
                Margin = new Thickness(0, 0, 0, 10)
            });

            var input = new TextBox
            {
                FontSize = 16,
                Margin = new Thickness(0, 0, 0, 10)
            };

            input.KeyDown += (sender, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    e.Handled = true;
                    window.DialogResult = true;
                    window.Close();
                }
                else if (e.Key == Key.Escape)
                {
                    e.Handled = true;
                    if (!string.IsNullOrWhiteSpace(input.Text))
                    {
                        input.Clear();
                    }
                    else
                    {
                        window.DialogResult = false;
                        window.Close();
                    }
                }
            };

            var button = new Button
            {
                Content = "OK",
                Width = 80,
                Height = 30,
                Margin = new Thickness(0, 10, 0, 0)
            };

            button.Click += (s, e) =>
            {
                window.DialogResult = true;
                window.Close();
            };

            stack.Children.Add(input);
            stack.Children.Add(button);
            window.Content = stack;

            input.Focus();

            return window.ShowDialog() == true ? input.Text : null;
        }

        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (MyTabControl.SelectedItem is not TabItem selectedTab)
                return;

            string tab = selectedTab.Header.ToString();
            DataGrid activeGrid = tab == "Mušterije" ? CustomerGrid : InstallmentGrid;

            var focused = FocusManager.GetFocusedElement(this);
            bool isInputFocused = focused is TextBox;

            // ESC – prvo proveri da li je neko polje fokusirano i očisti
            if (e.Key == Key.Escape)
            {
                    ClearAllInputFields();

                    if (tab == "Mušterije")
                        Keyboard.Focus(ImeBox);
                    else
                        Keyboard.Focus(InstImeBox);

                    return;
            }
            if (e.Key == Key.Enter)
            {
                // Ako je DataGrid aktivan i selektovan neki red → otvori prozor za naplatu
                if (activeGrid.IsKeyboardFocusWithin && activeGrid.SelectedItem != null)
                {
                    e.Handled = true;

                    if (tab == "Mušterije")
                        CustomerGrid_MouseDoubleClick(activeGrid, null);
                    else
                        InstallmentGrid_MouseDoubleClick(activeGrid, null);

                    return;
                }

                // Ako nije selektovana mušterija (dakle, unos novog kupca)
                if (tab == "Mušterije")
                {
                    if (!string.IsNullOrWhiteSpace(ImeBox.Text) &&
                        !string.IsNullOrWhiteSpace(PrezimeBox.Text) &&
                        !string.IsNullOrWhiteSpace(DugBox.Text) &&
                        DatumPicker.SelectedDate != null)
                    {
                        AddCustomer(sender, e);
                        ClearAllInputFields();
                        Keyboard.Focus(ImeBox);
                    }
                }
                else if (tab == "Otplata na rate")
                {
                    if (!string.IsNullOrWhiteSpace(InstImeBox.Text) &&
                        !string.IsNullOrWhiteSpace(InstPrezimeBox.Text) &&
                        !string.IsNullOrWhiteSpace(ArtikalBox.Text) &&
                        !string.IsNullOrWhiteSpace(CenaBox.Text) &&
                        !string.IsNullOrWhiteSpace(BrojRataBox.Text) &&
                        DatumKupovinePicker.SelectedDate != null)
                    {
                        AddInstallment(sender, e);
                        ClearAllInputFields();
                        Keyboard.Focus(InstImeBox);
                    }
                }

                return;
            }
            if (e.Key == Key.F1)
            {
                SearchBox.Focus();
            }
            if(e.Key == Key.F2)
            {
                HistoryButton_Click(e, e);
            }

            // Strelice ↑ ↓: pomeranje selekcije
            if (activeGrid.IsKeyboardFocusWithin)
            {
                int index = activeGrid.SelectedIndex;

                if (e.Key == Key.Up)
                {
                    e.Handled = true;
                    if (index > 0)
                        activeGrid.SelectedIndex = index - 1;
                }
                else if (e.Key == Key.Down)
                {
                    e.Handled = true;
                    if (index < activeGrid.Items.Count - 1)
                        activeGrid.SelectedIndex = index + 1;
                }
            }
            // Ako korisnik pritisne strelice van DataGrid-a, selektuj prvi red
            else if (e.Key == Key.Up || e.Key == Key.Down)
            {
                if (activeGrid.Items.Count > 0)
                {
                    e.Handled = true;
                    activeGrid.Focus();
                    activeGrid.SelectedIndex = 0;
                }
            }

            // Tab kontrola – Left / Right strelice menjaju tabove
            if (e.Key == Key.Left || e.Key == Key.Right)
            {
                int tabIndex = MyTabControl.SelectedIndex;
                int tabCount = MyTabControl.Items.Count;

                if (e.Key == Key.Left && tabIndex > 0)
                {
                    MyTabControl.SelectedIndex = tabIndex - 1;
                    e.Handled = true;
                }
                else if (e.Key == Key.Right && tabIndex < tabCount - 1)
                {
                    MyTabControl.SelectedIndex = tabIndex + 1;
                    e.Handled = true;
                }
            }
        }


        private void ClearAllInputFields()
        {
            ImeBox.Focus();
            ImeBox.Clear();
            PrezimeBox.Clear();
            BrojBox.Clear();
            DugBox.Clear();
            DatumPicker.SelectedDate = DateTime.Now;

            InstImeBox.Clear();
            InstPrezimeBox.Clear();
            InstBrojBox.Clear();
            ArtikalBox.Clear();
            CenaBox.Clear();
            BrojRataBox.Clear();
            DatumKupovinePicker.SelectedDate = DateTime.Now;
        }

    }
}