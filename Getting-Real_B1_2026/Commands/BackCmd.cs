using Getting_Real_B1_2026.Windows;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Commands
{
    class BackCmd : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {

            if(parameter is RegisterBicycleWindow vm)
            {
                
                CustomerWindow window = new CustomerWindow(); //Opretter en instans af objektet
                window.Show(); //Vis det nye vindue
                vm.Hide(); //Skjuler den nuværende vindue

            }
            if (parameter is CustomerWindow vm2)
            {

                MainWindow window = new MainWindow(); //Opretter en instans af objektet
                window.Show(); //Vis det nye vindue
                vm2.Hide(); //Skjuler den nuværende vindue

            }

        }

    }
}
