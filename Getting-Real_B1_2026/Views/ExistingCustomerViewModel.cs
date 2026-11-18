using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.Models.repo;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Data;

namespace Getting_Real_B1_2026.Views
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
            var repository = new CustomerRepository();
            Customers = new ObservableCollection<Customer>(repository.GetAll());
            FilteredCustomers = CollectionViewSource.GetDefaultView(Customers);
            FilteredCustomers.Filter = FilterCustomer;
        }

        private bool FilterCustomer(object item)
        {
            if (item is not Customer customer)
                return false;

            if (string.IsNullOrWhiteSpace(SearchText))
                return true;

            return customer.Name?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true
                || customer.PhoneNumber?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
