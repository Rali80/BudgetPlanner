using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BudgetPlanner.Models;
using BudgetPlanner.Services;

namespace BudgetPlanner.ViewModels
{
    public class AbsenceViewModel : Mvvm.ViewModelBase
    {
        private readonly BudgetService _budgetService;
        private DateTime _date = DateTime.Now;
        private AbsenceType _type;
        private decimal _salary = 360000; // Default: yearly salary
        private int _yearlyHours = 2080; // Default
        private decimal _calculatedSalary;
        private AbsenceRecord? _selectedAbsence;

        public AbsenceViewModel(BudgetService budgetService)
        {
            _budgetService = budgetService;
            AbsenceRecords = new ObservableCollection<AbsenceRecord>();
            AddCommand = new Mvvm.RelayCommand(async _ => await AddAbsence());
            DeleteCommand = new Mvvm.RelayCommand(async _ => await DeleteAbsence(), _ => SelectedAbsence != null);
            CalculateCommand = new Mvvm.RelayCommand(_ => Calculate());
            
            Task.Run(LoadData);
        }

        public ObservableCollection<AbsenceRecord> AbsenceRecords { get; }

        public AbsenceRecord? SelectedAbsence
        {
            get => _selectedAbsence;
            set
            {
                SetProperty(ref _selectedAbsence, value);
                (DeleteCommand as Mvvm.RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public DateTime Date
        {
            get => _date;
            set => SetProperty(ref _date, value);
        }

        public AbsenceType Type
        {
            get => _type;
            set => SetProperty(ref _type, value);
        }

        public decimal Salary
        {
            get => _salary;
            set => SetProperty(ref _salary, value);
        }

        public decimal CalculatedSalary
        {
            get => _calculatedSalary;
            set => SetProperty(ref _calculatedSalary, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CalculateCommand { get; }

        private async Task LoadData()
        {
            var records = await _budgetService.GetAbsenceRecordsAsync();
            App.Current.Dispatcher.Invoke(() =>
            {
                AbsenceRecords.Clear();
                foreach (var r in records) AbsenceRecords.Add(r);
            });
        }

        private async Task AddAbsence()
        {
            var rec = new AbsenceRecord { Date = Date, Type = Type };
            await _budgetService.AddAbsenceRecordAsync(rec);
            await LoadData();
        }

        private async Task DeleteAbsence()
        {
            if (SelectedAbsence != null)
            {
                await _budgetService.DeleteAbsenceRecordAsync(SelectedAbsence);
                await LoadData();
                SelectedAbsence = null;
            }
        }

        private void Calculate()
        {
            var monthRecords = AbsenceRecords.Where(r => r.Date.Month == DateTime.Now.Month && r.Date.Year == DateTime.Now.Year).ToList();
            CalculatedSalary = _budgetService.CalculateAdjustedSalary(Salary, _yearlyHours, monthRecords);
        }
    }
}
