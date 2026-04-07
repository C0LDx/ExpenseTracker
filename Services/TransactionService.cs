using ExpenseTracker.DTOs.Transaction;
using ExpenseTracker.Models;
using ExpenseTracker.Repositories.Interfaces;
using ExpenseTracker.Services.Interfaces;

namespace ExpenseTracker.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repo;
        public TransactionService(ITransactionRepository repo)
        {
            _repo = repo;
        }
        public async Task<TransactionResponseDto> CreateAsync(CreateTransactionDto dto, Guid userId)
        {
            var transaction = new Transaction
            {
                Amount = dto.Amount,
                Type = dto.Type,
                Category = dto.Category,
                Description = dto.Description,
                Date = dto.Date,
                UserId = userId
            };

            var created = await _repo.CreateAsync(transaction);
            return MapToDto(created);
        }

        public async Task DeleteAsync(Guid id, Guid userId)
        {
            var transaction = await _repo.GetByIdAndUserIdAsync(id, userId);
            if(transaction == null) throw new KeyNotFoundException($"Transaction {id} not found.");
            await _repo.DeleteAsync(transaction);
        }

        public async Task<IEnumerable<TransactionResponseDto>> GetAllAsync(Guid userId)
        {
            var transactions = await _repo.GetAllByUserIdAsync(userId);
            return transactions.Select(MapToDto);
        }

        public async Task<TransactionResponseDto> GetByIdAsync(Guid id, Guid userId)
        {
            var transaction = await _repo.GetByIdAndUserIdAsync(id, userId);
            if(transaction == null) throw new KeyNotFoundException($"Transaction {id} not found.");
            return MapToDto(transaction);
        }

        public async Task<MonthlySummaryDto> GetMonthlySummaryAsync(Guid userId, int year, int month)
        {
            var transactions = await _repo.GetByMonthAsync(userId, year, month);

            return new MonthlySummaryDto
            {
                Year = year,
                Month = month,
                TotalIncome = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount),
                TotalExpenses = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount)
            };
        }

        public async Task<TransactionResponseDto> UpdateAsync(Guid id, UpdateTransactionDto dto, Guid userId)
        {
            var transaction = await _repo.GetByIdAndUserIdAsync(id, userId);
            if(transaction == null) throw new KeyNotFoundException($"Transaction {id} not found.");

            if (dto.Amount.HasValue) transaction.Amount = dto.Amount.Value;
            if (dto.Type != null) transaction.Type = dto.Type;
            if (dto.Category != null) transaction.Category = dto.Category;
            if (dto.Description != null) transaction.Description = dto.Description;
            if (dto.Date.HasValue) transaction.Date = dto.Date.Value;

            var updated = await _repo.UpdateAsync(transaction);
            return MapToDto(updated);
        }

        private static TransactionResponseDto MapToDto(Transaction t)
        {
            return new TransactionResponseDto()
            {
                Id = t.Id,
                Amount = t.Amount,
                Type = t.Type,
                Category = t.Category,
                Description = t.Description,
                Date = t.Date,
                CreatedAt = t.CreatedAt
            };
        }
    }
}
