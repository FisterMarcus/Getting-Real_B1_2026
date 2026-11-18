using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.Views;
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
    /// Interaction logic for ExistingCustomerWindow.xaml
    /// </summary>
    public partial class ExistingCustomerWindow : Window
    {
        private string SearchText { get; set; } 
        public ExistingCustomerWindow()
        {
            InitializeComponent();
            DataContext = new ExistingCustomerViewModel();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            CustomerWindow window = new CustomerWindow();

            window.Show();
            this.Hide();
        }

        private void btnSelectCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (lbCustomers.SelectedItem is not Customer selectedCustomer)
            {
                MessageBox.Show("Vælg en kunde først.");
                return;
            }

            RegisterBicycleWindow window = new RegisterBicycleWindow(selectedCustomer);
            window.Show();
            this.Hide();
        }

        private void tbDiagnose_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

    }
}
