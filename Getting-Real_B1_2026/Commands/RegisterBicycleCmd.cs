using Getting_Real_B1_2026.Windows;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Commands
{
    class RegisterBicycleCmd : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            if (parameter is MainWindow vm)
            {

                CustomerWindow window = new CustomerWindow(); //Opretter en instans af objektet
                window.Show(); //Vis det nye vindue
                vm.Hide(); //Skjuler den nuværende vindue

            }
        }
    }
}
