using Getting_Real_B1_2026.Commands;
using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.Models.repo;
using Getting_Real_B1_2026.Views;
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

namespace Getting_Real_B1_2026.View;

public partial class RegisterBicycleWindow : Window
{
    public RegisterBicycleWindow(Customer selectedCustomer)
    {
        InitializeComponent();

        Controller controller = new Controller(
            new AgreementRepository(),
            new BicycleRespository(),
            new CustomerRepository(),
            new RepairRepository());

        var vm = new RegisterBicycleViewModel(selectedCustomer, controller);
        vm.CaseCreated += (s, e) =>
        {
            new MainWindow().Show();
            Close();
        };
        DataContext = vm;

        tbName.Text = selectedCustomer.Name;
        tbPhoneNumber.Text = selectedCustomer.PhoneNumber;
    }
}