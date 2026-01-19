using MySql.Data.MySqlClient;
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

namespace ikt
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        internal static Connect Conn = new Connect();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void fiu_Click(object sender, RoutedEventArgs e)
        {
            string names = File.ReadAllText(@"ferfi_nevek.txt", Encoding.UTF8);
            string[] namesArray = names.Split('\n');
            Random rnd = new Random();
            int namesNumber = rnd.Next(0, namesArray.Length);
            string output = namesArray[namesNumber];
            ker.Content = output;

            nem.Content = "male";

            int dateAsInt = 0;
            DateTime? selectedDate = szulmeg.SelectedDate;

            if (selectedDate.HasValue)
            {
                dateAsInt = int.Parse(selectedDate.Value.ToString("yyyyMMdd"));
            }

            int ev = 0;
            if (szulmeg.SelectedDate.HasValue)
            {
                ev = szulmeg.SelectedDate.Value.Year;
            }


            szul.Content = dateAsInt;
            int szulev = ev;
            int age = 2026 - szulev;
            double fizik = (age % 26.0) / 26.0 * 100;
            fiz.Content = fizik;
            double erzelem = (age % 28.0) / 28.0 * 100;
            erz.Content = erzelem;
            double mental = (age % 33.0) / 33.0 * 100;
            ment.Content = mental;

        }

        private void no_Click(object sender, RoutedEventArgs e)
        {
            string names = File.ReadAllText(@"noi_nevek.txt", Encoding.UTF8);
            string[] namesArray = names.Split('\n');
            Random rnd = new Random();
            int namesNumber = rnd.Next(0, namesArray.Length);
            string output = namesArray[namesNumber];
            ker.Content = output;

            nem.Content = "female";

            int dateAsInt = 0;
            DateTime? selectedDate = szulmeg.SelectedDate;

            if (selectedDate.HasValue)
            {
                dateAsInt = int.Parse(selectedDate.Value.ToString("yyyyMMdd"));
            }

            int ev = 0;
            if (szulmeg.SelectedDate.HasValue)
            {
                ev = szulmeg.SelectedDate.Value.Year;
            }


            szul.Content = dateAsInt;
            int szulev = ev;
            int age = 2026 - szulev;
            double fizik = (age % 26.0) / 26.0 * 100;
            fiz.Content = fizik;
            double erzelem = (age % 28.0) / 28.0 * 100;
            erz.Content = erzelem;
            double mental = (age % 33.0) / 33.0 * 100;
            ment.Content = mental;
        }

        private void db_Click(object sender, RoutedEventArgs e)
        {
            string Name = (string)ker.Content;
            string gender = (string)nem.Content;
            int date = (int)szul.Content;
            double fizik = (double)fiz.Content;
            double erze = (double)erz.Content;
            double mental = (double)ment.Content;
            Conn.Connection.Open();

            string sql = $"INSERT INTO `kid`(`Name`, `Gender`, `BirhtDate`, `physics`, `feelings`, `mentally`)" +
                $" VALUES ('{Name}','{gender}','{date}','{fizik}','{erze}','{mental}')";

            MySqlCommand cmd = new MySqlCommand(sql, Conn.Connection);
            cmd.ExecuteNonQuery();

            Conn.Connection.Close();

            MessageBox.Show("Sikeresen felvitte az adatbázisba.");
        }
    }
}