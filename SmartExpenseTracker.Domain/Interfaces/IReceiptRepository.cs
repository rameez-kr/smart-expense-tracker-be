using SmartExpenseTracker.Domain.Entities;

namespace SmartExpenseTracker.Domain.Interfaces
{
    public interface IReceiptRepository:IRepository<Receipt>
    {
        Task<Receipt?> GetByTransactionIdAsync(int transactionId);
    }
}
