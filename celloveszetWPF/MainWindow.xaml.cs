using celloveszetCLI;
using System.Collections.ObjectModel;
using System.IO;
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

namespace celloveszetWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ObservableCollection<Cellovo> cellovokOC;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                celloveszetCLI.Program.Beolvas();
                cellovokOC = new ObservableCollection<celloveszetCLI.Cellovo>(celloveszetCLI.Program.cellovok);
                dtgAdatok.ItemsSource = cellovokOC;
                MessageBox.Show("Sikeres beolvasás!");

            } catch (Exception ex)
            {
                MessageBox.Show($"Sikertelen beolvasás: {ex.Message}");
            }
        }

        private void btnHozzad_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNev.Text) &&
                !string.IsNullOrEmpty(txtloves1.Text) && int.Parse(txtloves1.Text) > 0 && int.Parse(txtloves1.Text) < 100 &&
                !string.IsNullOrEmpty(txtloves2.Text) && int.Parse(txtloves2.Text) > 0 && int.Parse(txtloves2.Text) < 100 &&
                !string.IsNullOrEmpty(txtloves3.Text) && int.Parse(txtloves3.Text) > 0 && int.Parse(txtloves3.Text) < 100 &&
                !string.IsNullOrEmpty(txtloves4.Text) && int.Parse(txtloves4.Text) > 0 && int.Parse(txtloves4.Text) < 100)
            {

                cellovokOC.Add(new Cellovo(txtNev.Text, int.Parse(txtloves1.Text), int.Parse(txtloves2.Text), int.Parse(txtloves3.Text), int.Parse(txtloves4.Text)));
                MessageBox.Show("Mentés sikeresen megtörtént!");
            }
            else
            {
                MessageBox.Show("Nem megfelelő értékek!");
            }
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using(StreamWriter sw = new("lovesek2.csv"))
                {
                    foreach (var cellovo in cellovokOC)
                    {
                        sw.WriteLine($"{cellovo.Nev};{cellovo.ElsoLoves};{cellovo.MasodikLoves};{cellovo.HarmadikLoves};{cellovo.NegyedikLoves}");
                    }
                    MessageBox.Show("Sikeres mentés!");
                }


            } catch (Exception ex)
            {
                MessageBox.Show($"Sikertelen mentés: {ex.Message}");
            }
        }
    }
}