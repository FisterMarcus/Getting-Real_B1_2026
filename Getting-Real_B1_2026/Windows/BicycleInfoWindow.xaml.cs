using Getting_Real_B1_2026.Commands;
using System.Windows;
using System.Windows.Input;

namespace Getting_Real_B1_2026.Windows
{
    public partial class BicycleInfoWindow : Window
    {
        public ICommand BackCmd { get; } = new BackCmd();
        public BicycleInfoWindow()
        {
            InitializeComponent();
            DataContext = this;
        }
    }
}
