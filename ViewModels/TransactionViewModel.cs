using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using BudgetPlanner.Models;
using BudgetPlanner.Services;
using System.Linq;
using System;

namespace BudgetPlanner.ViewModels
{
    public class TransactionViewModel : Mvvm.ViewModelBase
    {
        private readonly BudgetService _budgetService;
        private Transaction _selectedTransaction;
        private string _description = string.Empty;
        private decimal _amount;
        private TransactionType _type;
        private Category _selectedCategory;
        private bool _isRecurring;
        private Frequency _frequency;

        public TransactionViewModel(BudgetService budgetService)
        {
            _budgetService = budgetService;
            Transactions = new ObservableCollection<Transaction>();
            Categories = new ObservableCollection<Category>();

            LoadDataCommand = new Mvvm.RelayCommand(async _ => await LoadData());
            AddCommand = new Mvvm.RelayCommand(async _ => await AddTransaction(), _ => CanAddTransaction());
            DeleteCommand = new Mvvm.RelayCommand(async _ => await DeleteTransaction(), _ => SelectedTransaction != null);
            ClearCommand = new Mvvm.RelayCommand(_ => ClearForm());

            
            Task.Run(LoadData);
        }

        
        public ObservableCollection<Transaction> Transactions { get; }
        public ObservableCollection<Category> Categories { get; }

        public Category SelectedCategory
        {
            get => _selectedCategory;
            set 
            {
                SetProperty(ref _selectedCategory, value);
                (AddCommand as Mvvm.RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

       
        public string Description
        {
            get => _description;
            set 
            {
                SetProperty(ref _description, value);
                (AddCommand as Mvvm.RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public decimal Amount
        {
            get => _amount;
            set => SetProperty(ref _amount, value);
        }

        public TransactionType Type
        {
            get => _type;
            set => SetProperty(ref _type, value);
        }

        public bool IsRecurring
        {
            get => _isRecurring;
            set => SetProperty(ref _isRecurring, value);
        }

        public Frequency Frequency
        {
            get => _frequency;
            set => SetProperty(ref _frequency, value);
        }

        public Transaction SelectedTransaction
        {
            get => _selectedTransaction;
            set 
            {
                if(SetProperty(ref _selectedTransaction, value) && value != null)
                {
                    
                    Description = value.Description;
                    Amount = value.Amount;
                    Type = value.Type;
                    IsRecurring = value.IsRecurring;
                    Frequency = value.Frequency;
                    SelectedCategory = Categories.FirstOrDefault(c => c.Id == value.CategoryId);
                }
            }
        }

       
        public ICommand LoadDataCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }


        private async Task LoadData()
        {
            var txs = await _budgetService.GetTransactionsAsync();
            var cats = await _budgetService.GetCategoriesAsync();

            App.Current.Dispatcher.Invoke(() =>
            {
                Transactions.Clear();
                foreach (var t in txs) Transactions.Add(t);

                Categories.Clear();
                foreach (var c in cats) Categories.Add(c);
            });
        }

        private bool CanAddTransaction()
        {
            return !string.IsNullOrWhiteSpace(Description) && SelectedCategory != null;
        }

        private async Task AddTransaction()
        {
            try
            {
                var newTx = new Transaction
                {
                    Description = Description,
                    Amount = Amount,
                    Date = DateTime.Now,
                    Type = Type,
                    IsRecurring = IsRecurring,
                    Frequency = Frequency,
                    RecurringMonth = IsRecurring && Frequency == Frequency.Yearly ? DateTime.Now.Month : (int?)null,
                    CategoryId = SelectedCategory.Id
                };

                await _budgetService.AddTransactionAsync(newTx);
                await LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding transaction: {ex.Message}");
                
            }
        }

        private async Task DeleteTransaction()
        {
            if (SelectedTransaction != null)
            {
                await _budgetService.DeleteTransactionAsync(SelectedTransaction);
                await LoadData();
                ClearForm();
            }
        }

        private void ClearForm()
        {
            Description = string.Empty;
            Amount = 0;
            IsRecurring = false;
            SelectedTransaction = null;
            SelectedCategory = null; 
        }
    }
}
