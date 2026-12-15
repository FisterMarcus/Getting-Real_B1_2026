using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.View;
using System;
using System.Windows;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Commands
{
    public class UpdateCaseCmd : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            if (parameter is not BicycleInfoWindow vm)
            {
                return;
            }

            vm.BicycleInfoViewModel.UpdateCase(vm);

        }
    }
}