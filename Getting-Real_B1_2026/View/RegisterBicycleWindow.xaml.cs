using Getting_Real_B1_2026.Commands;
using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.Models.repo;
using Getting_Real_B1_2026.ViewModel;
using System;
using System.Collections.Generic;
using System.Security.RightsManagement;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Getting_Real_B1_2026.View
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class RegisterBicycleWindow : Window
    {
        private Controller _controller;
        private readonly AgreementRepository _agreementRepository;
        private readonly BicycleRespository _bicycleRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly RepairRepository _repairRepository;
        private RegisterBicycleViewModel _registerBicycleViewModel;

        public RegisterBicycleViewModel RegisterBicycleViewModel
        {
            get { return _registerBicycleViewModel; }
        }

        public readonly Customer _selectedCustomer;

        public ICommand BackCmd { get; } = new BackCmd();
        public ICommand CreateCaseCmd { get; } = new CreateCaseCmd();

        public RegisterBicycleWindow(Customer selectedCustomer)
        {
            InitializeComponent();
            
            _selectedCustomer = selectedCustomer;
            _agreementRepository = new AgreementRepository();
            _bicycleRepository = new BicycleRespository();
            _customerRepository = new CustomerRepository();
            _repairRepository = new RepairRepository();

            _controller = new Controller(_agreementRepository,_bicycleRepository,_customerRepository,_repairRepository);

            _registerBicycleViewModel = new RegisterBicycleViewModel(_controller);

            DataContext = this;
            
            tbName.Text = selectedCustomer.Name;
            tbPhoneNumber.Text = selectedCustomer.PhoneNumber;
        }
    }
}