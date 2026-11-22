using Getting_Real_B1_2026.Commands;
using System.Windows;
using System.Windows.Controls;
using Getting_Real_B1_2026.Models;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Windows
{
    public partial class BicycleInfoWindow : Window
    {
        public ICommand BackCmd { get; } = new BackCmd();
        public BicycleInfoWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        public BicycleInfoWindow(Customer customer) : this()
        {
            tbCustomerName.Text = customer.Name;
            tbPhoneNumber.Text = customer.PhoneNumber;
            cbBicycles.ItemsSource = customer.Bicycles;
            cbBicycles.SelectedIndex = customer.Bicycles.Count > 0 ? 0 : -1;
        }

        private void BicycleSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbBicycles.SelectedItem is Bicycle bicycle)
            {
                tbBrand.Text = bicycle.Brand;
                tbModel.Text = bicycle.Model;
            }
        }
    }
}
