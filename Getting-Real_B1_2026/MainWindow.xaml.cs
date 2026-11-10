using Getting_Real_B1_2026.Windows;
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

namespace Getting_Real_B1_2026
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

        private void btnRegistrerCykel_Click(object sender, RoutedEventArgs e)
        {
            CustomerWindow window = new CustomerWindow(); //Opretter en instans af objektet

            window.Show();  //Vis det nye vindue
            this.Hide();    //Skjuler den nuværende vindue
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}