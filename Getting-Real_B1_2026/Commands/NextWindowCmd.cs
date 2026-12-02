using Getting_Real_B1_2026.View;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Commands
{
    class NextWindowCmd : ICommand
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
                MainWindow => new CustomerOverviewWindow(), // lige under bruger vi pattern matching til at teste om vores selectedItem er en customer
                CustomerOverviewWindow overview when overview.Cards.SelectedItem is Models.Customer customer  //Tjekker om man har skrevet noget, før den går videre
                    => new BicycleInfoWindow(customer), // Man kommer over til bicycleInfoWindow på kunden ved at vi har brugt pattern matching til at få kunden.
                CustomerWindow => new ExistingCustomerWindow(),     //Man kommer ind i custommerWindow via RegisterBicycleCmd-filen
                BicycleInfoWindow => new MainWindow(),
                _ => null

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

