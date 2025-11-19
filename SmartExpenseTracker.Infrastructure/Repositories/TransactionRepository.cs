using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartExpenseTracker.Domain.Entities;
using SmartExpenseTracker.Domain.Enums;
using SmartExpenseTracker.Domain.Interfaces;
using SmartExpenseTracker.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpenseTracker.Infrastructure.Repositories
{
    public class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {

        public TransactionRepository(ApplicationDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<Transaction>> GetByUserIdAsync(int userId, int page = 1, int pageSize = 20)
        {
            return await _dbSet
                .Include(c => c.Category)
                .Include(r => r.Receipt)
                .Where(t => t.UserId == userId && !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetByUserIdWithFilterAsync(
            int userId,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int? categoryId = null,
            TransactionType? type = null,
            int page = 1,
            int pageSize = 20,
            string? sortBy = null,
            string? sortOrder = null)
        {

            var query = _dbSet
                .Include(c => c.Category)
                .Include(r => r.Receipt)
                .Where(t => t.UserId == userId && !t.IsDeleted)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(t => t.TransactionDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(t => t.TransactionDate <= toDate.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }

            if (type != null && type.HasValue)
            {
                query = query.Where(t => t.Type == type.Value);
            }

            switch (sortBy?.ToLower())
            {
                case "amount":
                    query = sortOrder?.ToLower() == "asc"
                        ? query.OrderBy(t => t.Amount)
                        : query.OrderByDescending(t => t.Amount);
                    break;
                case "transactiondate":
                    query = sortOrder?.ToLower() == "asc"
                        ? query.OrderBy(t => t.TransactionDate)
                        : query.OrderByDescending(t => t.TransactionDate);
                    break;
                default:
                    query = query.OrderByDescending(t => t.CreatedAt);
                    break;
            }

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetCountByUserIdWithFilterAsync(
            int userId,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int? categoryId = null,
            TransactionType? type = null)
        {
            var query = _dbSet.Where(t => t.UserId == userId && !t.IsDeleted).AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(t => t.TransactionDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(t => t.TransactionDate <= toDate.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }

            if (type != null && type.HasValue)
            {
                query = query.Where(t => t.Type == type.Value);
            }

            return await query.CountAsync();
        }

        public async Task<decimal> GetMonthlyTotalByCategoryAsync(int userId, int categoryId, string month)
        {
            var (startDate, endDate) = GetStartDateAndEndDate(month);

            return await _dbSet.Where(x => x.UserId == userId &&
            x.CategoryId == categoryId &&
            !x.IsDeleted &&
            x.TransactionDate >= startDate &&
            x.TransactionDate <= endDate).SumAsync(x => x.Amount);
        }

        public async Task<decimal> GetMonthlyTotalByUserIdAsync(int userId, string month, TransactionType? type = null)
        {
            var (startDate, endDate) = GetStartDateAndEndDate(month);
            var query = _dbSet.Where(x => x.UserId == userId &&
            !x.IsDeleted &&
            x.TransactionDate >= startDate &&
            x.TransactionDate <= endDate);
            if (type != null && type.HasValue)
            {
                query = query.Where(x => x.Type == type.Value);
            }

            return await query.SumAsync(x => x.Amount);
        }

        public async Task<IEnumerable<Transaction>> GetMonthlyTransactionsByUserIdAsync(int userId, string month)
        {
            var (startDate, endDate) = GetStartDateAndEndDate(month);
            return await _dbSet
                .Include(x => x.Category)
                .Where(x => x.UserId == userId &&
                        !x.IsDeleted &&
                        x.TransactionDate >= startDate &&
                        x.TransactionDate <= endDate)
                .OrderBy(x=>x.TransactionDate)
                .ToListAsync();
        }

        private (DateTime, DateTime) GetStartDateAndEndDate(string month)
        {
            var startDate = DateTime.ParseExact(month + "01", "yyyyMMdd", null);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            return (startDate, endDate);
        }
    }
}
