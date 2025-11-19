using SmartExpenseTracker.Domain.Common;

namespace SmartExpenseTracker.Domain.Entities
{
    public class Budget : BaseAuditableEntity
    {
        public decimal Amount { get; set; }
        public string Month { get; set; } = string.Empty;// Format: YYYYMM
        public int UserId { get; set; }
        public int? CategoryId { get; set; }
        public virtual User User { get; set; } = null!;
        public virtual Category? Category { get; set; }
        public DateTime MyProperty { get; set; }
        public DateTime MonthDate => DateTime.ParseExact(Month, "yyyyMM", null);
        public bool IsGlobal => CategoryId == null;
    }
}
