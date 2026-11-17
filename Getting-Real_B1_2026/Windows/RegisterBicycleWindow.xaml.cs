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


        public RegisterBicycleWindow()
        {
            InitializeComponent();

            _agreementRepository = new AgreementRepository();
            _bicycleRepository = new BicycleRespository();
            _customerRepository = new CustomerRepository();
            _repairRepository = new RepairRepository();

            Controller = new Controller(_agreementRepository,_bicycleRepository,_customerRepository,_repairRepository);
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            CustomerWindow window = new CustomerWindow(); //Opretter en instans af objektet

            window.Show();  //Vis det nye vindue
            this.Hide();    //Skjuler den nuværende vindue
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

            Bicycle bicycle = Controller.RegisterBicycle(brand, model);
            Controller.RegisterRepair(workDescription,bicycle);
            Controller.RegisterAgreement(price, bicycle);

            //Mangler at  den åbner til et nyt vindue efter man har oprettet sagen
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
