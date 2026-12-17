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

namespace pizzarendeles
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public class Pizza
        {
            public string Pizzaadatai { get; set; }
            public int Ár { get; set; }
            public string Név { get; set; }
            public string Lakcím { get; set; }
            public int Telefonszám { get; set; }

            public Pizza(string pizzaadatai,int ar, string Név, string Lakcím, int Telefonszám)
            {
                Pizzaadatai = pizzaadatai;
                this.Ár = ar;
                Név = Név;
                Lakcím = Lakcím;
                Telefonszám = Telefonszám;

            }
        }

        public List<Pizza> pizzak = new List<Pizza>();

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            string tetel = "";
            int ar = 0;

            if (m27.IsChecked == true)
            {
                tetel += "27 cm-es pizza, ";
                ar += 2000;
            }
                
            else if (m32.IsChecked == true)
            {
                tetel += "32 cm-es pizza, ";
                ar += 3000;
            }
                
            else if (m50.IsChecked == true)
            {
                tetel += "50 cm-es pizza, ";
                ar += 5000;
            }
                
            else
                tetel += "Nincs méret kiválasztva, ";
            tetel += " " + alap.Text + " alap";
            if(sajt.IsChecked == true)
            {
                tetel += "extra sajttal";
                ar += 500;
            }
            if (kukorica.IsChecked == true)
            {
                tetel += "extra kukoricával";
                ar += 500;
            }
            if (kolbasz.IsChecked == true)
            {
                tetel += "extra kolbásszal";
                ar += 500;
            }
            if (bab.IsChecked == true)
            {
                tetel += "extra babbal";
                ar += 500;
            }


            pizzak.Add(new Pizza(tetel,ar,Név,Lakcím,Telefonszám));

            datagrid.ItemsSource = pizzak;
            datagrid.Items.Refresh();
        }

        private void rendelesleadas(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Rendelés leadva!");
            pizzak.Clear();
            datagrid.Items.Refresh();
        }
    }
}