
using Getting_Real_B1_2026.Views;
using System.Windows;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Commands
{
        public class CreateCaseCmd : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter)
        {
            if (parameter is not RegisterBicycleViewModel vm)
                return;

            if (!vm.CreateCase())
                MessageBox.Show("Udfyld alle felter korrekt, før du opretter sagen.");
        }
    }
}