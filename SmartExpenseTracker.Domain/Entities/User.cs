using SmartExpenseTracker.Domain.Common;
using SmartExpenseTracker.Domain.Enums;

namespace SmartExpenseTracker.Domain.Entities
{
    public class User:BaseAuditableEntity
    {
        public string Email { get; set; }
        public string Name { get; set; }=string.Empty;
        public string PasswordHash { get; set; }=string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public bool IsEmailVerified { get; set; }
        public DateTime? LastLoginAt { get; set; }

        public virtual ICollection<Category> Categories { get; set; }=new List<Category>();
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public virtual ICollection<Budget> Budgets { get; set; } = new List<Budget>();

    }
}
