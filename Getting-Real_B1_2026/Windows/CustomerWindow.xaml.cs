using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Getting_Real_B1_2026.Windows
{
    /// <summary>
    /// Interaction logic for CustomerWindow.xaml
    /// </summary>
    public partial class CustomerWindow : Window
    {
        public CustomerWindow()
        {
            InitializeComponent();
        }

        

        private void Window_Closed(object sender, EventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnTilbage_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow(); //Opretter en instans af objektet

            window.Show();  //Vis det nye vindue
            this.Hide();    //Skjuler den nuværende vindue
        }

        private void btnNy_Click(object sender, RoutedEventArgs e)
        {
            RegisterBicycleWindow window = new RegisterBicycleWindow(); //Opretter en instans af objektet

            window.Show();  //Vis det nye vindue
            this.Hide();    //Skjuler den nuværende vindue
        }

        private void btnExisting_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
