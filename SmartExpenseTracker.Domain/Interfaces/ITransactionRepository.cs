using SmartExpenseTracker.Domain.Entities;
using SmartExpenseTracker.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpenseTracker.Domain.Interfaces
{
    public interface ITransactionRepository : IRepository<Transaction>
    {
        Task<IEnumerable<Transaction>> GetByUserIdAsync(int userId, int page = 1, int pageSize = 20);
        Task<IEnumerable<Transaction>> GetByUserIdWithFilterAsync(
            int userId,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int? categoryId = null,
            TransactionType? type = null,
            int page = 1,
            int pageSize = 20,
            string? sortBy = null,
            string? sortOrder = null);

        Task<int> GetCountByUserIdWithFilterAsync(
            int userId,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int? categoryId = null,
            TransactionType? type = null);

        Task<decimal> GetMonthlyTotalByUserIdAsync(int userId, string month, TransactionType? type = null);
        Task<decimal> GetMonthlyTotalByCategoryAsync(int userId, int categoryId, string month);
        Task<IEnumerable<Transaction>> GetMonthlyTransactionsByUserIdAsync(int userId, string month);

    }
}
