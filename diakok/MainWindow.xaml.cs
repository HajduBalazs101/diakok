using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace diakok
{
    public class  Diak
    {
        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }
        public int zsebpénz { get; set; }
        public string telefonTípus { get; set; }

        public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefonTípus;
        }
    }
    public class Nev
    {
        public string keresztnév { get; set; }
        public string vezetéknév { get; set; }

        public Nev(string keresztnév, string vezetéknév)
        {
            this.keresztnév = keresztnév;
            this.vezetéknév = vezetéknév;
        }
        public override string? ToString()
        {
            return vezetéknév + " " + keresztnév;
        }
    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public List<Diak> diakok;
        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string json = File.ReadAllText("diakok.json");
            diakok = JsonSerializer.Deserialize<List<Diak>>(json);
            dgrid.ItemsSource = diakok;
        }

        private void jsonkiiras(List<Diak> lista)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fileba = JsonSerializer.Serialize<List<Diak>>(lista, options);
            File.WriteAllText("diakok.json", fileba);
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Nev nev = new Nev(keresztnev.Text, vezeteknev.Text);
                Diak ujdiak = new Diak(nev, telefonszam.Text, emailcim.Text, int.Parse(zsebpenz.Text), telefonTipus.Text);
                diakok.Add(ujdiak);
                dgrid.Items.Refresh();
                jsonkiiras(diakok);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message,"Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if(dgrid.SelectedItem is Diak)
            {
                diakok.Remove((Diak)dgrid.SelectedItem);
                dgrid.Items.Refresh();
                jsonkiiras(diakok);
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            torles(sender, e);
            hozzaadas(sender, e);
            keresztnev.Text = "";
            vezeteknev.Text = "";
            telefonszam.Text = "";
            emailcim.Text = "";
            zsebpenz.Text = "";
            telefonTipus.SelectedIndex = -1;
        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            if(dgrid.SelectedItem is Diak)
            {
                Diak diak = (Diak)dgrid.SelectedItem;
                keresztnev.Text = diak.név.keresztnév;
                vezeteknev.Text = diak.név.vezetéknév;
                telefonszam.Text = diak.telefonszám;
                emailcim.Text = diak.emailcím;
                zsebpenz.Text = diak.zsebpénz.ToString();
                if(diak.telefonTípus.ToLower() == "android")
                {
                    telefonTipus.SelectedIndex = 0;
                }
                else if (diak.telefonTípus.ToLower() == "ios" || diak.telefonTípus.ToLower() == "iphone")
                {
                    telefonTipus.SelectedIndex = 1;
                }
                else
                {
                    telefonTipus.SelectedIndex = 2;
                }
            }
        }
    }
}