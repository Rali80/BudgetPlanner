using System;
using System.Linq;
using System.Threading.Tasks;
using BudgetPlanner.Models;
using BudgetPlanner.Services;

namespace BudgetPlanner.ViewModels
{
    public class DashboardViewModel : Mvvm.ViewModelBase
    {
        private readonly BudgetService _budgetService;
        private decimal _forecastAmount;
        private string _forecastText = string.Empty;
        private decimal _totalIncome;
        private decimal _totalExpenses;
        private decimal _balance;
        private int _absenceCount;
        private decimal _absenceImpact;

        public DashboardViewModel(BudgetService budgetService)
        {
            _budgetService = budgetService;
            Task.Run(RefreshDataAsync);
        }

        public decimal ForecastAmount
        {
            get => _forecastAmount;
            set => SetProperty(ref _forecastAmount, value);
        }

        public string ForecastText
        {
            get => _forecastText;
            set => SetProperty(ref _forecastText, value);
        }

        public decimal TotalIncome
        {
            get => _totalIncome;
            set => SetProperty(ref _totalIncome, value);
        }

        public decimal TotalExpenses
        {
            get => _totalExpenses;
            set => SetProperty(ref _totalExpenses, value);
        }

        public decimal Balance
        {
            get => _balance;
            set => SetProperty(ref _balance, value);
        }

        public int AbsenceCount
        {
            get => _absenceCount;
            set => SetProperty(ref _absenceCount, value);
        }

        public decimal AbsenceImpact
        {
            get => _absenceImpact;
            set => SetProperty(ref _absenceImpact, value);
        }

        public async void RefreshData()
        {
            await RefreshDataAsync();
        }

        private async Task RefreshDataAsync()
        {
            try
            {
                var transactions = await _budgetService.GetTransactionsAsync();
                var absences = await _budgetService.GetAbsenceRecordsAsync();
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                // Filter transactions for this month
                var thisMonthTx = transactions.Where(t => 
                    t.Date.Month == currentMonth && t.Date.Year == currentYear).ToList();

                // Filter absences for this month
                var thisMonthAbsences = absences.Where(a => 
                    a.Date.Month == currentMonth && a.Date.Year == currentYear).ToList();

                // Calculate totals
                var income = thisMonthTx.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
                var expenses = thisMonthTx.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

                // Estimate absence impact (assuming 360000 kr yearly, 2080 hours)
                // Each day = 8 hours. Deduction = 8 * (360000/2080) = 1384.62 per day
                // Reimbursement = 80% = 1107.69 per day
                // Net impact per day = -1384.62 + 1107.69 = -276.93 kr
                decimal netImpactPerDay = -276.93m;
                decimal absenceImpact = thisMonthAbsences.Count * netImpactPerDay;

                App.Current.Dispatcher.Invoke(() =>
                {
                    TotalIncome = income;
                    TotalExpenses = expenses;
                    Balance = income - expenses;
                    AbsenceCount = thisMonthAbsences.Count;
                    AbsenceImpact = absenceImpact;
                });

                // Forecast for next month (recurring items)
                var nextMonth = DateTime.Now.AddMonths(1);
                var forecast = _budgetService.CalculateForecast(nextMonth.Year, nextMonth.Month);

                App.Current.Dispatcher.Invoke(() =>
                {
                    ForecastAmount = forecast;
                    ForecastText = $"Prognos för {nextMonth:MMMM yyyy}";
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error refreshing dashboard: {ex.Message}");
            }
        }
    }
}
