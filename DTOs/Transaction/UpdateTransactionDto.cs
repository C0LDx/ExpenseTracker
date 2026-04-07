using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.DTOs.Transaction
{
    public class UpdateTransactionDto
    {
        [Range(0.01, double.MaxValue)]
        public decimal? Amount { get; set; }

        [RegularExpression("Income|Expense")]
        public string? Type { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime? Date { get; set; }
    }
}
