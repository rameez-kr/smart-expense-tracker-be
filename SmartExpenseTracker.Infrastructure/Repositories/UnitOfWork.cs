using Microsoft.EntityFrameworkCore.Storage;
using SmartExpenseTracker.Domain.Interfaces;
using SmartExpenseTracker.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpenseTracker.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWorks
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction _transaction;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Users = new UserRepository(_context);
            Transactions = new TransactionRepository(_context);
            Categories = new CategoryRespository(_context);
            Budgets = new BudgetRepository(_context);
            Receipts = new ReceiptRepository(_context);
        }
        public IUserRepository Users { get; }

        public ITransactionRepository Transactions { get; }

        public ICategoryRepository Categories { get; }

        public IBudgetRepository Budgets { get; }

        public IReceiptRepository Receipts { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
        public void Dispose()
        {
           _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
