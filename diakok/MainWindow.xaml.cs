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

namespace diakok
{
    public class  Diak
    {
    
    }
    public class Nev
    {
        public string keresztnév { get; set; }
        public string vezetéknév { get; set; }
    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {

        }
    }
}