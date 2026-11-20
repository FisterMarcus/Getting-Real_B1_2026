using Getting_Real_B1_2026.Commands;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Windows
{
    public partial class CustomerOverviewWindow : Window
    {

        public ICommand OverviewBackCmd { get; } = new BackCmd();

        private sealed record OverviewCustomer(string Name, string PhoneNumber, string[] Bicycles);

        private readonly OverviewCustomer[] customers =
        [
            new("Egon Einer", "+45 97636746", ["Cykel1 info", "Cykel1 info"]),
            new("Egon Einer", "+45 97636746", ["Cykel1 info", "Cykel1 info"])
        ];

        public CustomerOverviewWindow()
        {
            InitializeComponent();
            Cards.ItemsSource = customers;
        }

        private void SearchChanged(object sender, TextChangedEventArgs e)
        {
            string query = SearchBox.Text.Trim();
            Cards.ItemsSource = customers.Where(customer =>
                customer.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                customer.PhoneNumber.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        private void BackClicked(object sender, RoutedEventArgs e) => Close();
    }
}
