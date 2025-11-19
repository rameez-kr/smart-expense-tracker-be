namespace SmartExpenseTracker.Domain.Interfaces
{
    public interface IUnitOfWorks : IDisposable
    {
        IUserRepository Users { get; }
        ITransactionRepository Transactions { get; }
        ICategoryRepository Categories { get; }
        IBudgetRepository Budgets { get; }
        IReceiptRepository Receipts { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
