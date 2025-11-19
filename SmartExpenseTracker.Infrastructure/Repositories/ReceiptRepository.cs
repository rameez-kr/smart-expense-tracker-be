using Microsoft.EntityFrameworkCore;
using SmartExpenseTracker.Domain.Entities;
using SmartExpenseTracker.Domain.Interfaces;
using SmartExpenseTracker.Infrastructure.Data;

namespace SmartExpenseTracker.Infrastructure.Repositories
{
    public class ReceiptRepository : Repository<Receipt>, IReceiptRepository
    {
        public ReceiptRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Receipt?> GetByTransactionIdAsync(int transactionId)
        {
            return await _dbSet.FirstOrDefaultAsync(r => r.TransactionId == transactionId && !r.IsDeleted);
        }
    }
}
