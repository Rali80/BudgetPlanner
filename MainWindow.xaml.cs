using System.Windows;
using BudgetPlanner.ViewModels;

namespace BudgetPlanner
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}