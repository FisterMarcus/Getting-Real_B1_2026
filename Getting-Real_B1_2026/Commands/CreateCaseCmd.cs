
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
                !double.TryParse(vm.tbPrice.Text, out double _))
            {
                //Vi er godt klare over at dette ikke er hensigtsmæssigt.
                MessageBox.Show("Udfyld alle felter korrekt, før du opretter sagen.");
                return;
            }

            vm.RegisterBicycleViewModel.CreateCase(vm);

            // Vi åbner vores nye vindue og lukker det vindue vi var i.
            MainWindow newWindow = new MainWindow();

            newWindow.Show();
            vm.Close();
        }
    }
}
