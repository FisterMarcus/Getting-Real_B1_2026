using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.View;
using System;
using System.Collections.Generic;
using System.Text;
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
            if (parameter is not RegisterBicycleWindow vm)
            {
                return;
            }
            string brand = vm.tbBrand.Text;
            string model = vm.tbModel.Text;
            string workDescription = vm.tbDiagnose.Text;

            if (!double.TryParse(vm.tbPrice.Text, out double price))
            {
                MessageBox.Show("Skriv et tal ved price!");
                return;
            }
            
            Bicycle bicycle = vm.Controller.RegisterBicycle(brand, model, vm._selectedCustomer);

            Repair repair = new Repair(workDescription);

            vm.Controller.RegisterRepair(repair, bicycle); //Regner med at vi kan save repair ud fra bicycle id

            DateTime agreedPickupDate = DateTime.Now;
            agreedPickupDate = agreedPickupDate.AddDays(7);
            Agreement agreement = new Agreement(price, agreedPickupDate);
            
            
            vm.Controller.RegisterAgreement(agreement, bicycle);



            MainWindow newWindow = new MainWindow();

            newWindow.Show();
            vm.Close();
        }

    }
            
}

