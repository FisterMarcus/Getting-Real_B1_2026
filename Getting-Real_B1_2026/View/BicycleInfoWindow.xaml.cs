using Getting_Real_B1_2026.Commands;
using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.Models.repo;
using Getting_Real_B1_2026.ViewModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Getting_Real_B1_2026.View
{
    public partial class BicycleInfoWindow : Window
    {
        public Customer? SelectedCustomer;

        private BicycleInfoViewModel _bicycleInfoViewModel;
        public BicycleInfoViewModel BicycleInfoViewModel
        {
            get { return _bicycleInfoViewModel; }
        }

        private Datahandler _dataHandler;
        public Datahandler DataHandler
        {
            get { return _dataHandler; }
        }

        private Controller _controller;
        public Controller Controller
        {
            get { return _controller; }
        }
        private readonly AgreementRepository _agreementRepository;
        private readonly BicycleRespository _bicycleRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly RepairRepository _repairRepository;

        public ICommand BackCmd { get; } = new BackCmd();
        public ICommand UpdateCaseCmd { get; } = new UpdateCaseCmd();


        public BicycleInfoWindow(Customer customer)
        {
            InitializeComponent();
            DataContext = this;
            _dataHandler = new Datahandler();
            _agreementRepository = new AgreementRepository();
            _bicycleRepository = new BicycleRespository();
            _customerRepository = new CustomerRepository();
            _repairRepository = new RepairRepository();

            _controller = new Controller(_agreementRepository, _bicycleRepository, _customerRepository, _repairRepository);

            _bicycleInfoViewModel = new BicycleInfoViewModel(_controller);

            SelectedCustomer = customer;
            tbCustomerName.Text = customer.Name;
            tbPhoneNumber.Text = customer.PhoneNumber;
            cbBicycles.ItemsSource = customer.Bicycles;
            cbBicycles.SelectedIndex = customer.Bicycles.Count > 0 ? 0 : -1;

            BicycleChange();
            
        }

        private void BicycleChange()
        {
            if (cbBicycles.SelectedItem is Bicycle bicycle)
            {
                tbBrand.Text = bicycle.Brand;
                tbModel.Text = bicycle.Model;
                Agreement? agreement = DataHandler.GetAgreementByBicycle(bicycle);
                Repair? repair = DataHandler.GetRepairByBicycle(bicycle);

                cbStatus.ItemsSource = Enum.GetValues(typeof(RepairStatus));

                if (agreement != null && repair != null)
                {
                    tbPrice.Text = agreement.AgreedPrice.ToString();
                    tbPickupDate.Text = agreement.AgreedPickupDate.ToString();
                    tbDiagnose.Text = repair.WorkDescription;

                    cbStatus.SelectedIndex = (int)repair.Status;
                }

            }
        }

        private void BicycleSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BicycleChange();
        }
    }
}
