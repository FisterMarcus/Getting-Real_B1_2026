using Getting_Real_B1_2026.Commands;
using Getting_Real_B1_2026.Models;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Views
{
    public class RegisterBicycleViewModel
    {
        private readonly Controller _controller;
        private readonly Customer _customer;

        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string Diagnose { get; set; } = "";
        public string Price { get; set; } = "";

        public ICommand CreateCaseCmd { get; } = new CreateCaseCmd();
        public ICommand BackCmd { get; } = new BackCmd();

        public event EventHandler? CaseCreated;

        public RegisterBicycleViewModel(Customer customer, Controller controller)
        {
            _customer = customer;
            _controller = controller;
        }

        public bool CreateCase()
        {
            // Validering før noget gemmes
            if (string.IsNullOrWhiteSpace(Brand) ||
                string.IsNullOrWhiteSpace(Model) ||
                !double.TryParse(Price, out double price))
            {
                return false;
            }

            Bicycle bicycle = _controller.RegisterBicycle(Brand, Model, _customer);

            Repair repair = new Repair(Diagnose);
            _controller.RegisterRepair(repair, bicycle);

            // Afhentning sættes til 7 dage fra nu
            Agreement agreement = new Agreement(price, DateTime.Now.AddDays(7));
            _controller.RegisterAgreement(agreement, bicycle);

            CaseCreated?.Invoke(this, EventArgs.Empty);
            return true;
        }
    }
}