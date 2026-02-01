using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetPlanner.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public TransactionType Type { get; set; }

        public bool IsRecurring { get; set; }

        public Frequency Frequency { get; set; }

        public int? RecurringMonth { get; set; } // 1-12, for Yearly recurrence

        // Foreign Key
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
