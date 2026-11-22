using Getting_Real_B1_2026.Commands;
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
        public ICommand RegisterBicycleCmd { get; } = new RegisterBicycleCmd();
        public ICommand NextWindowCmd { get; } = new NextWindowCmd();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void OpenCustomerOverview(object sender, RoutedEventArgs e)
        {
            new CustomerOverviewWindow { Owner = this }.ShowDialog();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}