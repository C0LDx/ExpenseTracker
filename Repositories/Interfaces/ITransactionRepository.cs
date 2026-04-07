using ExpenseTracker.Models;

namespace ExpenseTracker.Repositories.Interfaces
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetAllByUserIdAsync(Guid userId);
        Task<Transaction?> GetByIdAndUserIdAsync(Guid id, Guid userId);
        Task<Transaction> CreateAsync(Transaction transaction);
        Task<Transaction> UpdateAsync(Transaction transaction);
        Task DeleteAsync(Transaction transaction);
        Task<IEnumerable<Transaction>> GetByMonthAsync(Guid id, int year, int month);
    }
}
