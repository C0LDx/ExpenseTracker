using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.DTOs.Transaction
{
    public class CreateTransactionDto
    {
        [Required, Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required, RegularExpression("Income|Expense", ErrorMessage = "Type must be 'Income' or 'Expense'")]
        public string Type { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime Date { get; set; }
    }
}
