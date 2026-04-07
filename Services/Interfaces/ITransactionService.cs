using ExpenseTracker.DTOs.Transaction;

namespace ExpenseTracker.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionResponseDto>> GetAllAsync(Guid userId);
        Task<TransactionResponseDto> GetByIdAsync(Guid id, Guid userId);
        Task<TransactionResponseDto> CreateAsync(CreateTransactionDto dto, Guid userId);
        Task<TransactionResponseDto> UpdateAsync(Guid id, UpdateTransactionDto dto, Guid userId);
        Task DeleteAsync(Guid id, Guid userId);
        Task<MonthlySummaryDto> GetMonthlySummaryAsync(Guid userId, int year, int month);
    }
}
