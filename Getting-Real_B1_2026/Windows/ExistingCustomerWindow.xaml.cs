using Getting_Real_B1_2026.Commands;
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
        public ICommand NextWindowCmd { get; } = new NextWindowCmd();
        public ICommand BackCmd { get; } = new BackCmd();
        private string SearchText { get; set; } 
        public ExistingCustomerWindow()
        {
            InitializeComponent();
            DataContext = new ExistingCustomerViewModel();
        }
        //Q her:
        //Skal vi ikke det samme, som jeg nævnte en anden klasse (CommandBinde)
        private void btnSelectCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (lbCustomers.SelectedItem is not Customer selectedCustomer)
            {
                MessageBox.Show("Vælg en kunde først.");
                return;
            }

            RegisterBicycleWindow window = new RegisterBicycleWindow(selectedCustomer);
            window.Show();
            this.Close();
        }



        private void tbDiagnose_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void tbDiagnose_IsHitTestVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }

        private void tbSearch_IsHitTestVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }
    }
}
