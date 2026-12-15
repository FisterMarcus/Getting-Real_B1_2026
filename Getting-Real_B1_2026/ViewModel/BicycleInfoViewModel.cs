using Getting_Real_B1_2026.Commands;
using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.View;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Getting_Real_B1_2026.ViewModel
{
    public class BicycleInfoViewModel
    {
        public ICommand NextWindowCmd { get; } = new NextWindowCmd();

        private Controller _controller;
        public BicycleInfoViewModel(Controller controller)
        {
            _controller = controller;
        }

        public void UpdateCase(object? parameter)
        {
            if (parameter is not BicycleInfoWindow cw)
            {
                return;
            }

            // Alt tjekkes FØR vi sletter noget, så programmet aldrig crasher på tomme felter
            if (cw.cbBicycles.SelectedItem is not Bicycle bicycle ||
                cw.cbStatus.SelectedItem is not RepairStatus status ||
                string.IsNullOrWhiteSpace(cw.tbBrand.Text) ||
                string.IsNullOrWhiteSpace(cw.tbModel.Text) ||
                !double.TryParse(cw.tbPrice.Text, out double price) ||
                !DateTime.TryParse(cw.tbPickupDate.Text, out DateTime pickupDate))
            {
                MessageBox.Show("Udfyld alle felter korrekt, før du opdaterer sagen.");
                return;
            }

            try
            {
                Customer customer = cw.SelectedCustomer;

                _controller.BicycleRespository.Remove(bicycle);

                if (status != RepairStatus.Afhentet)
                {
                    Bicycle newBicycle = _controller.RegisterBicycle(cw.tbBrand.Text, cw.tbModel.Text, customer);
                    _controller.RegisterRepair(new Repair(cw.tbDiagnose.Text, status), newBicycle);
                    _controller.RegisterAgreement(new Agreement(price, pickupDate), newBicycle);

                    MessageBox.Show("Sagen er nu opdateret.");
                }
                else
                {
                    MessageBox.Show("Sagen er nu slettet.");
                }

                NextWindowCmd.Execute(parameter);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"Noget gik galt i databasen: {ex.Message}");
            }
        }
    }
}
