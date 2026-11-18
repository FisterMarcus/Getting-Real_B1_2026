using Getting_Real_B1_2026.Commands;
using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.Models.repo;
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
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class RegisterBicycleWindow : Window
    {
        private readonly Controller Controller;
        private readonly AgreementRepository _agreementRepository;
        private readonly BicycleRespository _bicycleRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly RepairRepository _repairRepository;
        private readonly Customer _selectedCustomer;

        public ICommand BackCmd { get; } = new BackCmd();

        public RegisterBicycleWindow(Customer selectedCustomer)
        {
            InitializeComponent();
            DataContext = this;
            _selectedCustomer = selectedCustomer;
            _agreementRepository = new AgreementRepository();
            _bicycleRepository = new BicycleRespository();
            _customerRepository = new CustomerRepository();
            _repairRepository = new RepairRepository();

            Controller = new Controller(_agreementRepository,_bicycleRepository,_customerRepository,_repairRepository);

            tbName.Text = selectedCustomer.Name;
            tbPhoneNumber.Text = selectedCustomer.PhoneNumber;
        }

        private void btnCreateCase_Click(object sender, RoutedEventArgs e)
        {
            string brand = tbBrand.Text;
            string model = tbModel.Text;
            string workDescription = tbDiagnose.Text;

            if (!double.TryParse(tbPrice.Text, out double price))
            {
                MessageBox.Show("Skriv et tal ved price!");
                return;
            }

            Bicycle bicycle = Controller.RegisterBicycle(brand, model, _selectedCustomer);
            Controller.RegisterRepair(workDescription,bicycle); //Regner med at vi kan save repair ud fra bicycle id
            Controller.RegisterAgreement(price, bicycle);       //samme her

            //Mangler at  den åbner til et nyt vindue efter man har oprettet sagen
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
