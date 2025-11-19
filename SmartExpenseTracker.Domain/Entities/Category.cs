using SmartExpenseTracker.Domain.Common;
using SmartExpenseTracker.Domain.Enums;

namespace SmartExpenseTracker.Domain.Entities
{
    public class Category:BaseAuditableEntity
    {
        public string Name { get; set; } = string.Empty;
        public TransactionType Type { get; set; }
        public string? Color { get; set; }
        public bool IsDefault { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public virtual ICollection<Budget> Budgets { get; set; }=new List<Budget>();
    }
}
