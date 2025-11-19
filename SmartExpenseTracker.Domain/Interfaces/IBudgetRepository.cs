using SmartExpenseTracker.Domain.Entities;

namespace SmartExpenseTracker.Domain.Interfaces
{
    public interface IBudgetRepository:IRepository<Budget>
    {
        Task<IEnumerable<Budget>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Budget>> GetByUserIdAndMonthAsync(int userId, string month);
        Task<Budget?> GetByUserIdMonthAndCategoryAsync(int userId, string month, int? categoryId);
        Task<bool> ExistsForUserMonthAndCategoryAsync(int userId, string month,int? categoryId, int? excludeId = null);
    }
}
