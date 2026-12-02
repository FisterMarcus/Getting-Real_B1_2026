
using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.View;
using System;
using System.Windows;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Commands
{
    public class CreateCaseCmd : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            // vi tjekker om det vindue vi er inde i er RegisterBicycleWindow,
            // hvis ikke return = knappen gør ikke noget.
            // Pattern matching
            if (parameter is not RegisterBicycleWindow vm)
            {
                return;
            }

            
            if (string.IsNullOrWhiteSpace(vm.tbBrand.Text) ||
                string.IsNullOrWhiteSpace(vm.tbModel.Text) ||
                !double.TryParse(vm.tbPrice.Text, out double price))
            {
                MessageBox.Show("Udfyld alle felter korrekt, før du opretter sagen.");
                return;
            }

            // Vi sætter vores variabler til vores textboxs text.
            string brand = vm.tbBrand.Text;
            string model = vm.tbModel.Text;
            string workDescription = vm.tbDiagnose.Text;

            // Vi opretter vores cykel med repair og agreement.
            Bicycle bicycle = vm.Controller.RegisterBicycle(
                brand, model, vm._selectedCustomer);

            Repair repair = new Repair(workDescription);
            vm.Controller.RegisterRepair(repair, bicycle);

            // Vi sætter datoen til lige nu og tilføjer 7 dage til afhentningsdatoen.
            DateTime agreedPickupDate = DateTime.Now;
            agreedPickupDate = agreedPickupDate.AddDays(7);

            Agreement agreement = new Agreement(price, agreedPickupDate);
            vm.Controller.RegisterAgreement(agreement, bicycle);

            // Vi åbner vores nye vindue og lukker det vindue vi var i.
            MainWindow newWindow = new MainWindow();

            newWindow.Show();
            vm.Close();
        }
    }
}
