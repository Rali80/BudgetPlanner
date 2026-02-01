using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BudgetPlanner.Data;
using BudgetPlanner.Models;

namespace BudgetPlanner.Services
{
    public class BudgetService
    {
        public BudgetService()
        {
        }

        public async Task<List<Transaction>> GetTransactionsAsync()
        {
            using (var context = new AppDbContext())
            {
                return await context.Transactions
                                     .Include(t => t.Category)
                                     .OrderByDescending(t => t.Date)
                                     .ToListAsync();
            }
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            using (var context = new AppDbContext())
            {
                return await context.Categories.ToListAsync();
            }
        }

        public async Task AddTransactionAsync(Transaction transaction)
        {
            using (var context = new AppDbContext())
            {
                // Re-attach category if needed to avoid duplication
                if (transaction.CategoryId != 0)
                {
                     // If we just set ID, we don't need to attach the object if we don't want to update it.
                     // But EF might try to add it if it's in the navigation property.
                     // Safe bet: set nav prop to null if we trust the ID, 
                     // OR attach it as Unchanged.
                     transaction.Category = null; // Let EF resolve by ID
                }

                context.Transactions.Add(transaction);
                await context.SaveChangesAsync();
            }
        }

        public async Task UpdateTransactionAsync(Transaction transaction)
        {
            using (var context = new AppDbContext())
            {
                context.Transactions.Update(transaction);
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteTransactionAsync(Transaction transaction)
        {
            using (var context = new AppDbContext())
            {
                context.Transactions.Remove(transaction);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<AbsenceRecord>> GetAbsenceRecordsAsync()
        {
             using (var context = new AppDbContext())
             {
                 return await context.AbsenceRecords.OrderByDescending(d => d.Date).ToListAsync();
             }
        }

        public async Task AddAbsenceRecordAsync(AbsenceRecord record)
        {
            using (var context = new AppDbContext())
            {
                context.AbsenceRecords.Add(record);
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteAbsenceRecordAsync(AbsenceRecord record)
        {
            using (var context = new AppDbContext())
            {
                var existing = await context.AbsenceRecords.FindAsync(record.Id);
                if (existing != null)
                {
                    context.AbsenceRecords.Remove(existing);
                    await context.SaveChangesAsync();
                }
            }
        }

        // Forecast Logic
        public decimal CalculateForecast(int year, int month)
        {
            using (var context = new AppDbContext())
            {
                // Get all recurring transactions
                var recurring = context.Transactions.Where(t => t.IsRecurring).AsNoTracking().ToList();
                
                decimal totalInfo = 0;

                foreach (var item in recurring)
                {
                    bool applies = false;
                    if (item.Frequency == Frequency.Monthly)
                    {
                        applies = true;
                    }
                    else if (item.Frequency == Frequency.Yearly && item.RecurringMonth == month)
                    {
                        applies = true;
                    }

                    if (applies)
                    {
                        if (item.Type == TransactionType.Income)
                            totalInfo += item.Amount;
                        else
                            totalInfo -= item.Amount;
                    }
                }

                return totalInfo;
            }
        }

        // Salary Calculation (Extra Feature Logic)
        public decimal CalculateAdjustedSalary(decimal yearlySalary, int yearlyHours, List<AbsenceRecord> absencesForMonth)
        {

            // Hourly rate
            decimal hourlyRate = yearlySalary / yearlyHours;

            // VAB cap check: 7.5 PBB = 410,000 SEK
            decimal vabSalaryBase = yearlySalary > 410000 ? 410000 : yearlySalary;
            decimal vabHourlyRate = vabSalaryBase / yearlyHours;

            decimal totalDeduction = 0;
            decimal totalReimbursement = 0; // 80%

            foreach (var abs in absencesForMonth)
            {
                if (abs.Type == AbsenceType.Sick)
                {
                    decimal deduction = 8 * hourlyRate;
                    decimal addition = deduction * 0.80m;
                    
                    totalDeduction += deduction;
                    totalReimbursement += addition;
                }
                else if (abs.Type == AbsenceType.VAB)
                {
                    decimal deduction = 8 * hourlyRate; // Real deduction
                    decimal reimbursementBase = 8 * vabHourlyRate; // Capped base
                    decimal addition = reimbursementBase * 0.80m;

                    totalDeduction += deduction;
                    totalReimbursement += addition;
                }
            }

            return (yearlySalary / 12) - totalDeduction + totalReimbursement;
        }
    }
}
