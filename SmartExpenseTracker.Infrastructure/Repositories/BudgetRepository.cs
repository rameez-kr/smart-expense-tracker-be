using Microsoft.EntityFrameworkCore;
using SmartExpenseTracker.Domain.Entities;
using SmartExpenseTracker.Domain.Interfaces;
using SmartExpenseTracker.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpenseTracker.Infrastructure.Repositories
{
    public class BudgetRepository : Repository<Budget>, IBudgetRepository
    {
        public BudgetRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsForUserMonthAndCategoryAsync(int userId, string month, int? categoryId, int? excludeId = null)
        {
            var query = _dbSet.Where(b => b.UserId == userId &&
                                          b.Month == month &&
                                          b.CategoryId == categoryId &&
                                          !b.IsDeleted);
            if (excludeId.HasValue)
            {
                query = query.Where(b => b.Id != excludeId.Value);
            }
            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Budget>> GetByUserIdAndMonthAsync(int userId, string month)
        {
            return await _dbSet
               .Include(b => b.Category)
               .Where(b => b.UserId == userId && b.Month==month && !b.IsDeleted)
               .OrderBy(b => b.Category != null ? b.Category.Name : "")
               .ToListAsync();
        }

        public async Task<IEnumerable<Budget>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                 .Include(b => b.Category)
                 .Where(b => b.UserId == userId && !b.IsDeleted)
                 .OrderBy(b => b.Category != null ? b.Category.Name : "")
                 .ToListAsync();
       }

        public async Task<Budget?> GetByUserIdMonthAndCategoryAsync(int userId, string month, int? categoryId)
        {
            return await _dbSet
               .Include(b => b.Category)
               .FirstOrDefaultAsync(b => b.UserId == userId && b.Month == month && b.CategoryId==categoryId && !b.IsDeleted);
        }
    }
}
