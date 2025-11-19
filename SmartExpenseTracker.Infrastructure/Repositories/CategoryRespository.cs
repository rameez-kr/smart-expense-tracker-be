using Microsoft.EntityFrameworkCore;
using SmartExpenseTracker.Domain.Entities;
using SmartExpenseTracker.Domain.Enums;
using SmartExpenseTracker.Domain.Interfaces;
using SmartExpenseTracker.Infrastructure.Data;

namespace SmartExpenseTracker.Infrastructure.Repositories
{
    public class CategoryRespository : Repository<Category>, ICategoryRepository
    {
        public CategoryRespository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Category>> GetByUserIdAndTypeAsync(int userId, TransactionType type)
        {
            return await _dbSet
                .Where(c => c.UserId == userId && c.Type == type && !c.IsDeleted)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetByUserIdAsync(int userId)
        {
           return await _dbSet
                .Where(c => c.UserId == userId && !c.IsDeleted)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<bool> HasTransactionsAsync(int categoryId)
        {
            return await _context.Transactions.AnyAsync(c => c.CategoryId == categoryId && !c.IsDeleted);
        }

        public async Task<bool> NameExistsForUserAsync(int userId, string name, int? excludeId = null)
        {
           var query = _dbSet
                .Where(c => c.UserId == userId && c.Name.ToLower() == name.ToLower() && !c.IsDeleted);
            if (excludeId.HasValue)
            {
                query = query.Where(c => c.Id != excludeId.Value);
            }
            return await query.AnyAsync();
        }
    }
}
