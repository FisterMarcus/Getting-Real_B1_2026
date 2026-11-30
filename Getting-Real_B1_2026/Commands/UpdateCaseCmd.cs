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

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            if (parameter is not BicycleInfoWindow cw)
            {
                return;
            }
            
            NextWindowCmd.Execute(parameter);
            Customer? customer = cw.SelectedCustomer;
            if (cw.cbBicycles.SelectedItem is Bicycle bicycle)
            {
                Datahandler dataHandler = cw.DataHandler;

                Controller controller = cw.Controller;
                Enum.TryParse<RepairStatus>(cw.cbStatus.SelectedItem.ToString(), out RepairStatus status);

                controller.BicycleRespository.Remove(bicycle);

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
    
