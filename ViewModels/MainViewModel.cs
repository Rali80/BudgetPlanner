using System.Windows.Input;
using BudgetPlanner.Services;

namespace BudgetPlanner.ViewModels
{
    public class MainViewModel : Mvvm.ViewModelBase
    {
        private readonly BudgetService _budgetService;
        private Mvvm.ViewModelBase _currentView;

        public MainViewModel()
        {
            _budgetService = new BudgetService();
            
           
            TransactionsVM = new TransactionViewModel(_budgetService);
            DashboardVM = new DashboardViewModel(_budgetService);
            AbsenceVM = new AbsenceViewModel(_budgetService);

           
            CurrentView = DashboardVM;

            NavigateCommand = new Mvvm.RelayCommand(Navigate);
        }

        public TransactionViewModel TransactionsVM { get; }
        public DashboardViewModel DashboardVM { get; }
        public AbsenceViewModel AbsenceVM { get; }

        public Mvvm.ViewModelBase CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public ICommand NavigateCommand { get; }

        private void Navigate(object? parameter)
        {
            if (parameter is string destination)
            {
                switch (destination)
                {
                    case "Dashboard":
                        CurrentView = DashboardVM;
                        DashboardVM.RefreshData(); 
                        break;
                    case "Transactions":
                        CurrentView = TransactionsVM;
                        break;
                    case "Absence":
                        CurrentView = AbsenceVM;
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
