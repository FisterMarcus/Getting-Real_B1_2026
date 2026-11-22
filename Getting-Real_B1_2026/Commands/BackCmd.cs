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
            if (parameter is not Window currentWindow)
            {
                return;
            }

            // Vælger det vindue, der skal åbnes, ud fra det aktuelle vindue.
            // Hvis vinduestypen ikke er understøttet, returnerer switchen null.
            Window? newWindow = currentWindow switch
            {
                RegisterBicycleWindow => new CustomerWindow(),
                CustomerWindow => new MainWindow(),
                CustomerOverviewWindow => new MainWindow(),
                ExistingCustomerWindow => new CustomerWindow(),
                BicycleInfoWindow => new CustomerOverviewWindow(),
                _=> null

            };

            if (newWindow is null)
            {
                return;
            }

            newWindow.Show();
            currentWindow.Close();
        }

    }
}
