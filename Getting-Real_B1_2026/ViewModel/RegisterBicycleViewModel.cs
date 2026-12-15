using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.Models.repo;
using Getting_Real_B1_2026.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection.Metadata;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace Getting_Real_B1_2026.ViewModel
{
    public class RegisterBicycleViewModel
    {
        private readonly Controller _controller;

        public RegisterBicycleViewModel(Controller controller)
        {
            _controller = controller;
        }


        public void CreateCase(object? parameter)
        {
            if (parameter is not RegisterBicycleWindow vm)
            {
                return;
            }

            if (!double.TryParse(vm.tbPrice.Text, out double price))
            {
                return;
            }

            // Vi sætter vores variabler til vores textboxs text.
            string brand = vm.tbBrand.Text;
            string model = vm.tbModel.Text;
            string workDescription = vm.tbDiagnose.Text;

            // Vi opretter vores cykel med repair og agreement.
            Bicycle bicycle = _controller.RegisterBicycle(
                brand, model, vm._selectedCustomer);

            Repair repair = new Repair(workDescription);
            _controller.RegisterRepair(repair, bicycle);

            // Vi sætter datoen til lige nu og tilføjer 7 dage til afhentningsdatoen.
            DateTime agreedPickupDate = DateTime.Now;
            agreedPickupDate = agreedPickupDate.AddDays(7);

            Agreement agreement = new Agreement(price, agreedPickupDate);
            _controller.RegisterAgreement(agreement, bicycle);
        }

    }
}
