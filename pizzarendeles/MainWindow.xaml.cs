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

            public Pizza(string pizzaadatai,int ar )
            {
                Pizzaadatai = pizzaadatai;
                this.Ár = ar;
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


            pizzak.Add(new Pizza(tetel,ar));

            datagrid.ItemsSource = pizzak;
            datagrid.Items.Refresh();
        }
    }
}