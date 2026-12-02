using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.View;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Commands
{
    public class UpdateCaseCmd : ICommand
    {
        public ICommand NextWindowCmd { get; } = new NextWindowCmd();
        public event EventHandler? CanExecuteChanged;

        // Vi tjekker om knappen skal kunne bruges, hvis den returner false, så kommer man ikke ned til execute
        public bool CanExecute(object? parameter) // Forstil dig at parameter er vinduet i koden
        {
            // Vi burde indefor at vi tester om der står noget i felterne for at man kan execute
            return true;
        }

        public void Execute(object? parameter)
        {
            if (parameter is not BicycleInfoWindow cw) // Pattern matching
            {
                return;
            }
            
            Customer? customer = cw.SelectedCustomer;
            if (cw.cbBicycles.SelectedItem is Bicycle bicycle)
            {
                Datahandler dataHandler = cw.DataHandler;
                Controller controller = cw.Controller;

                Enum.TryParse<RepairStatus>(cw.cbStatus.SelectedItem.ToString(), out RepairStatus status);

                controller.BicycleRespository.Remove(bicycle);
                NextWindowCmd.Execute(parameter);

                if (status != RepairStatus.Afhentet && customer != null)
                {
                    Bicycle newBicycle = controller.RegisterBicycle(cw.tbBrand.Text, cw.tbModel.Text, customer);
                    Repair newRepair = new Repair(cw.tbDiagnose.Text, status);
                    Agreement newAgreement = new Agreement(int.Parse(cw.tbPrice.Text), DateTime.Parse(cw.tbPickupDate.Text));

                    controller.RegisterRepair(newRepair, newBicycle);
                    controller.RegisterAgreement(newAgreement, newBicycle);

                    MessageBox.Show("Sagen er nu opdateret.");
                    return;
                }

                MessageBox.Show("Sagen er nu slettet.");

            }
        }
    }
 }
    
