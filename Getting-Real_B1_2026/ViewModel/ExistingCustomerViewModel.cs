using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.Models.repo;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Data;

namespace Getting_Real_B1_2026.ViewModel
{
    public class ExistingCustomerViewModel : INotifyPropertyChanged
    {
        private string _searchText = string.Empty;

        public ObservableCollection<Customer> Customers { get; }
        public ICollectionView FilteredCustomers { get; }

        public string SearchText
        {
            get => _searchText;
            set
            {
                value ??= string.Empty;
                if (_searchText == value)
                    return;

                _searchText = value;
                OnPropertyChanged();
                FilteredCustomers.Refresh();
            }
        }

        public ExistingCustomerViewModel()
        {
            CustomerRepository repository = new CustomerRepository();
            Customers = new ObservableCollection<Customer>(repository.GetAll());
            FilteredCustomers = CollectionViewSource.GetDefaultView(Customers);
            FilteredCustomers.Filter = FilterCustomer;
        }

        // CollectionView kalder metoden for hver kunde. En tom søgning viser alle kunder;
        // ellers vises kun kunder, hvor navn eller telefonnummer indeholder vores search result.
        private bool FilterCustomer(object item) // Den skal modtage object pga. .Filter forventer et object.
        {
            if (item is not Customer customer)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                return true;
            }
            //StringComparison.OrdinalIgnoreCase gør at ikke tjekker efter om man skriver det med småt eller størt.
            bool nameMatches = customer.Name?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true;
            bool phoneNumberMatches = customer.PhoneNumber?.Contains(SearchText) == true;

            return nameMatches || phoneNumberMatches; //Hvis enten Name eller PhoneNumber matcher så retuner vi true til filteret
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
