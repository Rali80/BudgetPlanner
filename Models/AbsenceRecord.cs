using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetPlanner.Models
{
    public class AbsenceRecord
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public AbsenceType Type { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DeductionAmount { get; set; }
    }
}
