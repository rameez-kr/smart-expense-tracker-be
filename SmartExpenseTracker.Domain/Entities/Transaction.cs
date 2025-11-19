using SmartExpenseTracker.Domain.Common;
using SmartExpenseTracker.Domain.Enums;

namespace SmartExpenseTracker.Domain.Entities
{
    public class Transaction : BaseAuditableEntity
    {
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? Note { get; set; }
        public TransactionType Type { get; set; }
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = new Category();
        public int UserId { get; set; }
        public virtual User User { get; set; } = new User();
        public virtual Receipt? Receipt { get; set; }
    }
}
