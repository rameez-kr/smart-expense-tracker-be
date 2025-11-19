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
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email.ToLower() == email.ToLower() && !u.IsDeleted);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower() && !u.IsDeleted);
        }

        public async Task<int> GetSearchCountAsync(string? searchQuery)
        {
            var query = _dbSet.AsQueryable();
            if (!string.IsNullOrEmpty(searchQuery))
            {
                var searchTerm = searchQuery.ToLowerInvariant();
                query= query.Where(u => u.Name.ToLower().Contains(searchTerm) || u.Email!.ToLower().Contains(searchTerm));   
            }
            return await query.CountAsync(u => !u.IsDeleted);
        }

        public async Task<IEnumerable<User>> SearchUserAsync(string? searchQuery, int page, int pageSize)
        {
            var query = _dbSet.AsQueryable();
            if (!string.IsNullOrEmpty(searchQuery))
            {
                var searchTerm = searchQuery.ToLowerInvariant();
                query = query.Where(u => u.Name.ToLower().Contains(searchTerm) || u.Email!.ToLower().Contains(searchTerm));
            }
            query = query.Where(u => !u.IsDeleted)
                         .OrderByDescending(x=>x.CreatedAt)
                         .Skip((page - 1) * pageSize)
                         .Take(pageSize);
            return await query.ToListAsync();
        }
    }
}
