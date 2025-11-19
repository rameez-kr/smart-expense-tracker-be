using SmartExpenseTracker.Domain.Entities;
using SmartExpenseTracker.Domain.Enums;

namespace SmartExpenseTracker.Domain.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IEnumerable<Category>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Category>> GetByUserIdAndTypeAsync(int userId, TransactionType type);
        Task<bool> NameExistsForUserAsync(int userId, string name, int? excludeId = null);
        Task<bool> HasTransactionsAsync(int categoryId);
    }
}
