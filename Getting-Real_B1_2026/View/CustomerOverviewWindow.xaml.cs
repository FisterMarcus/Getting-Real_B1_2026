using Getting_Real_B1_2026.Commands;
using System.Windows;
using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.ViewModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace Getting_Real_B1_2026.View
{
    public partial class CustomerOverviewWindow : Window
    {

        public ICommand BackCmd { get; } = new BackCmd();

        private readonly ExistingCustomerViewModel viewModel = new ExistingCustomerViewModel();

        public CustomerOverviewWindow()
        {
            InitializeComponent();
            Cards.ItemsSource = viewModel.FilteredCustomers;
            DataContext = this;
        }

        private void SearchChanged(object sender, TextChangedEventArgs e)
        {
            viewModel.SearchText = SearchBox.Text.Trim();
        }
        //Q her:
        //Tænker vi ikke vi skal commandbinde denne OpenBicycleInfoClicked?
        private void OpenBicycleInfoClicked(object sender, RoutedEventArgs e)
        {
            if (Cards.SelectedItem is not Customer customer)
            {
                MessageBox.Show(this, "Vælg en kunde først.", "Vælg kunde",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            new BicycleInfoWindow(customer).Show();
            Close();
        }
    }
}
